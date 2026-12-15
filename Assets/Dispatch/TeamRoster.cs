using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PosJaga
{
    public sealed class TeamRoster : MonoBehaviour
    {
        [Serializable] public class Member
        {
            public string label;
            [TextArea] public string first, familiar, trusted, tired;
            public Button tab;
            public RawImage portrait;
        }

        public class State
        {
            public int energy = 4, shared;
            public string memory, chapter;
            public string Bond => shared == 0 ? "Baru kenal" : shared < 3 ? "Mulai akrab" : "Saling percaya";
            public string Condition => energy <= 1 ? "Lelah" : energy < 4 ? "Cukup tenaga" : "Bugar";
        }

        public SeasonDispatch dispatch;
        public Member[] members;
        public GameObject panel;
        public Text nameLabel, skill, bond, condition, caption, body, askLabel;
        public Button ask, close;
        public Image[] energy, trust;
        [Range(1, 4)] public int workload = 2;
        [Range(0, 4)] public int chapterRest = 1;
        [Range(0, 2)] public float restSeconds = 1.2f;
        [Range(0, 1)] public float briefingSeconds = .65f;

        State[] states;
        int selected;
        bool talking;

        void Awake()
        {
            for (int i = 0; i < members.Length; i++)
            {
                int index = i;
                members[i].tab.onClick.AddListener(() => Pick(index));
            }
            ask.onClick.AddListener(() => { talking = !talking; ShowMessage(); });
            close.onClick.AddListener(() => {
                panel.SetActive(false);
                dispatch.room.Return();
            });
        }

        // Rebuild only from the active slot's prefix. Reopening the radio never adds effort.
        public void Refresh()
        {
            panel.SetActive(false);
            var choices = dispatch.desk.Choices;
            states = members.Select(_ => new State()).ToArray();
            for (int i = 0; i < choices.Length; i++)
            {
                var report = dispatch.reports[i];
                bool a = choices[i] == 'A';
                string lead = SeasonDesk.FormatFor(a ? report.leadA : report.leadB, choices);
                string helper = a ? report.helperA : report.helperB;
                string memory = a ? report.memoryA : report.memoryB;
                bool nextChapter = i + 1 < dispatch.reports.Length &&
                    report.key.Split('-')[0] != dispatch.reports[i+1].key.Split('-')[0];
                for (int j = 0; j < members.Length; j++)
                {
                    var state = states[j];
                    string name = members[j].label;
                    bool primary = !report.broadcast && lead == name;
                    bool support = name == helper;
                    if (primary || support)
                    {
                        state.shared++;
                        state.memory = primary || report.broadcast ? memory :
                            (a ? report.supportA : report.supportB);
                        state.chapter = "Bab " + report.key.Substring(1, report.key.IndexOf('-') - 1);
                    }
                    int effort = primary ? workload : support && !report.broadcast ? 1 : report.broadcast ? 0 : -1;
                    state.energy = Mathf.Clamp(state.energy - effort, 0, 4);
                    if (nextChapter) state.energy = Mathf.Min(4, state.energy + chapterRest);
                }
                if ((nextChapter || report.key == "B5-P2") && dispatch.desk.film.breaks)
                {
                    var breaks = dispatch.desk.film.breaks;
                    int chapter = report.key[1] - '1';
                    string friend = breaks.Friend(chapter);
                    if (friend == null) continue;
                    var state = Status(friend);
                    state.shared++;
                    state.memory = breaks.Memory(chapter);
                    state.chapter = "Waktu santai Bab " + (chapter + 1);
                }
            }
        }

        int Index(string label) => Array.FindIndex(members, m => m.label == label);
        public State Status(string label) => states[Index(label)];

        public float Preparation(string label)
        {
            var state = Status(label);
            float briefing = state.shared >= 3 ? 0 : state.shared > 0 ? briefingSeconds * .5f : briefingSeconds;
            return briefing + (state.energy <= 1 ? restSeconds : state.energy < 4 ? restSeconds * .35f : 0);
        }

        string Reply(int index)
        {
            var member = members[index];
            var state = states[index];
            if (state.energy <= 1) return member.tired;
            return state.shared >= 3 ? member.trusted : state.shared > 0 ? member.familiar : member.first;
        }

        public string Preview(string label)
        {
            var state = Status(label);
            string cue = state.energy <= 1 ? "Jeda singkat" :
                state.shared >= 3 ? "Langsung berangkat" : state.shared > 0 ? "Koordinasi singkat" : "Terima arahan";
            return cue + "   /   “" + Reply(Index(label)) + "”";
        }

        public void Open()
        {
            panel.SetActive(true);
            int index = 0;
            for (int i = 0; i < members.Length; i++)
            {
                var member = members[i];
                member.portrait.texture = dispatch.people.First(p => p.label == member.label).photo;
                if (states[i].energy < states[index].energy) index = i;
            }
            Pick(index);
            EventSystem.current.SetSelectedGameObject(members[index].tab.gameObject);
        }

        void Pick(int index)
        {
            selected = index;
            talking = false;
            for (int i = 0; i < members.Length; i++)
                members[i].tab.image.color = i == index ? dispatch.gold : dispatch.paper;
            var state = states[index];
            nameLabel.text = members[index].label;
            skill.text = dispatch.people.First(p => p.label == nameLabel.text).skill;
            bond.text = state.Bond;
            condition.text = state.Condition;
            for (int i = 0; i < energy.Length; i++)
                energy[i].color = i < state.energy ? (state.energy <= 1 ? dispatch.coral : dispatch.mint) : Color.white * .32f;
            for (int i = 0; i < trust.Length; i++)
                trust[i].color = i < state.shared ? dispatch.gold : Color.white * .32f;
            ShowMessage();
        }

        void ShowMessage()
        {
            var state = states[selected];
            askLabel.text = talking ? "Lihat kenangan" : "Tanya kesiapan";
            if (talking)
            {
                caption.text = "Kabar dari " + members[selected].label;
                body.text = "“" + Reply(selected) + "”";
            }
            else if (state.shared == 0)
            {
                caption.text = "Belum ada tugas bersama";
                body.text = "Makin sering bekerja sama, makin singkat waktu koordinasi. Bergantian bertugas membantu memulihkan tenaga.";
            }
            else
            {
                caption.text = $"Kenangan terakhir   /   {state.chapter}     ·     {state.shared} kerja sama";
                body.text = "“" + state.memory + "”";
            }
        }
    }
}
