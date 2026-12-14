using System;

namespace PosJaga
{
    // One letter per confirmed decision, in B1-P1 through B1-P3 order.
    public sealed class MorningShift
    {
        public enum Phase { Welcome, Report, Result, Log }
        public Phase Screen { get; private set; }
        public string Decisions { get; private set; } = "";
        public int ReportNumber => Screen == Phase.Report ? Decisions.Length + 1 : Decisions.Length;
        public string GateOfficer => Decisions.StartsWith("A") ? "Rani" : "Damar";
        public string AisleOfficer => GateOfficer == "Rani" ? "Pak Seno" : "Rani";
        public bool Rerouted => Decisions.Length >= 2 && Decisions[1] == 'B';
        public bool Visitors => Decisions.Length == 3 && Decisions[2] == 'A';

        public void Advance()
        {
            switch (Screen)
            {
                case Phase.Welcome:
                    Screen = Phase.Report;
                    break;
                case Phase.Result:
                    Screen = Decisions.Length == 3 ? Phase.Log : Phase.Report;
                    break;
                case Phase.Log:
                    Decisions = "";
                    Screen = Phase.Welcome;
                    break;
            }
        }

        public void Choose(char choice)
        {
            if (Screen != Phase.Report || (choice != 'A' && choice != 'B'))
                return;
            Decisions += choice;
            Screen = Phase.Result;
        }

        public void Review(string saved)
        {
            if (Screen != Phase.Welcome || !IsComplete(saved))
                return;
            Decisions = saved;
            Screen = Phase.Log;
        }

        public static bool IsComplete(string saved)
        {
            return saved != null && saved.Length == 3 && saved.Trim('A', 'B').Length == 0;
        }

        public enum Station { Standby, Gate, Aisle }

        public Station Assignment(string person)
        {
            if (ReportNumber == 3 || Decisions.Length == 0)
                return Station.Standby;
            if (person == GateOfficer)
                return Station.Gate;
            if (Decisions.Length == 2 && !Rerouted && person == AisleOfficer)
                return Station.Aisle;
            return Station.Standby;
        }

        public string Summary(int number)
        {
            switch (number)
            {
                case 1:
                    return GateOfficer == "Rani"
                        ? "Rani memasang papan cadangan dan mengantar keluarga ke pintu masuk."
                        : "Damar membetulkan papan utama. Bu Lilis menunjukkan pintu masuk.";
                case 2:
                    return Rerouted
                        ? "Ari mengalihkan troli lewat belakang. Ia kini jadi kontakmu di area pengiriman."
                        : AisleOfficer + " dan Bu Lilis menata area tunggu. Pembeli dan troli lewat bergantian.";
                case 3:
                    return Visitors
                        ? "Pengunjung mengikuti papan ke gerbang timur. Bu Lilis mengarahkan para kurir."
                        : "Kurir melapor ke gerbang sebelum masuk. Pengunjung mengikuti papan petunjuk.";
                default:
                    throw new ArgumentOutOfRangeException(nameof(number));
            }
        }
    }
}
