using System.Collections.Generic;
using UnityEngine;

namespace PosJaga
{
    // Layout in local coordinates on the wooden tray. The camera looks along +Z.
    public sealed class MarketTable : MonoBehaviour
    {
        [SerializeField] Material paint;
        [SerializeField] Camera deskCamera;
        readonly Dictionary<string, Material> colors = new();
        Transform tray, cart, arrow, rani, damar, seno;
        GameObject spare, queue, delivery, crates, visitors, courier;
        Vector3 raniTarget, damarTarget, senoTarget, cartTarget;
        static readonly Vector3 Patrol = new(2.53f, .1f, -.25f);
        static readonly Vector3 Workshop = new(-4.36f, .1f, .26f);
        static readonly Vector3 Post = new(.1f, .1f, -3.17f);
        static readonly Vector3 Gate = new(3.56f, .1f, .26f);
        static readonly Vector3 Aisle = new(.46f, .1f, -.58f);
        const string Cream = "FFF0C9", Green = "218882", Red = "DF6048", Ink = "344951";
        const string Wood = "AA6244", Honey = "F8B84B", White = "FFFBED";

        public void Frame(float scale)
        {
            deskCamera.orthographicSize = Screen.height / (128f * scale);
            deskCamera.transform.position = new Vector3(3.94f, 0, 0) - deskCamera.transform.forward * 30;
        }

        public Vector3 MapPoint(float x, float z)
        {
            return deskCamera.WorldToScreenPoint(tray.TransformPoint(x, .9f, z));
        }

        Transform Group(Transform parent, string label, float x, float y, float z)
        {
            var obj = new GameObject(label).transform;
            obj.SetParent(parent, false);
            obj.localPosition = new Vector3(x, y, z);
            return obj;
        }

        Transform Piece(Transform parent, string color, float x, float y, float z,
            float width, float height, float depth, PrimitiveType type = PrimitiveType.Cube)
        {
            if (!colors.TryGetValue(color, out var material))
            {
                ColorUtility.TryParseHtmlString("#" + color, out Color tint);
                material = new Material(paint) { color = tint, name = color };
                colors.Add(color, material);
            }
            GameObject obj = GameObject.CreatePrimitive(type);
            Destroy(obj.GetComponent<Collider>());
            obj.GetComponent<MeshRenderer>().sharedMaterial = material;
            Transform part = obj.transform;
            part.SetParent(parent, false);
            part.localPosition = new Vector3(x, y, z);
            part.localScale = new Vector3(width, height, depth);
            return part;
        }

        Transform Ball(Transform parent, string color, float x, float y, float z, float size)
        {
            return Piece(parent, color, x, y, z, size, size, size, PrimitiveType.Sphere);
        }

        void Desk()
        {
            for (int i = -8; i <= 8; i++)
                Piece(transform, i % 2 == 0 ? "B87753" : "C68359", 0, -.83f, i * 2.4f, 64, .4f, 2.385f);

            var radio = Group(transform, "Radio", 5.2f, -.62f, 6.2f);
            radio.localEulerAngles = new Vector3(0, -12, 0);
            Piece(radio, Ink, 0, .35f, 0, 3.5f, .7f, 1.7f);
            Piece(radio, "91DBBA", .67f, .72f, .25f, 1.45f, .06f, .55f);
            for (int i = 0; i < 6; i++)
                Piece(radio, "1C343F", -1.4f + i * .18f, .71f, 0, .09f, .05f, 1.1f);
            for (int i = 0; i < 3; i++)
                Piece(radio, i == 0 ? Red : Cream, .13f + i * .51f, .76f, -.4f, .32f, .08f, .32f, PrimitiveType.Cylinder);
            Piece(radio, Ink, -1.35f, .46f, 1.5f, .12f, .12f, 2.6f);

            var cup = Group(transform, "Teh", -6.05f, -.63f, 4);
            Piece(cup, Cream, 0, .06f, 0, 1.85f, .06f, 1.85f, PrimitiveType.Cylinder);
            Piece(cup, White, 0, .5f, 0, 1.24f, .43f, 1.24f, PrimitiveType.Cylinder);
            Piece(cup, "873C22", 0, .938f, 0, 1.06f, .01f, 1.06f, PrimitiveType.Cylinder);
            Piece(cup, White, -.68f, .57f, 0, .55f, .21f, .33f);
            var book = Group(transform, "Buku giliran", -5.55f, -.62f, -5.85f);
            book.localEulerAngles = new Vector3(0, 18, 0);
            Piece(book, Green, 0, .08f, 0, 3.2f, .15f, 3.1f);
            Piece(book, Cream, 0, .18f, 0, 3, .12f, 2.9f);
            for (int i = 0; i < 6; i++)
                Piece(book, "CEAE8A", 0, .246f, 1 - .33f * i, 2.5f, .01f, .03f);
            Piece(book, Honey, 0, .34f, .45f, 2.35f, .14f, .14f).localEulerAngles = new Vector3(0, -18, 0);
        }

        void Tree(float x, float z, float size)
        {
            var tree = Group(tray, "Pohon", x, 0, z);
            tree.localScale = Vector3.one * size;
            Piece(tree, Wood, 0, .47f, 0, .19f, .85f, .19f);
            Ball(tree, "58A367", 0, 1, 0, 1);
            Ball(tree, "83C65B", .14f, 1.35f, -.09f, .77f);
            Ball(tree, "99CC59", -.35f, .98f, -.14f, .62f);
        }

        void Kiosk(float x, float z, string color, string fruit)
        {
            var shop = Group(tray, "Kios", x, 0, z);
            Piece(shop, Cream, 0, .63f, .25f, 1.62f, 1.22f, 1.16f);
            Piece(shop, "4E4842", 0, .79f, -.34f, 1.36f, .68f, .05f);
            Piece(shop, Wood, 0, .35f, -.54f, 1.72f, .57f, .56f);
            Piece(shop, Honey, 0, .65f, -.55f, 1.78f, .1f, .63f);
            Piece(shop, color, 0, 1.31f, .48f, 1.95f, .2f, 1);
            for (int i = -3; i <= 3; i++)
            {
                string stripe = i % 2 == 0 ? Cream : color;
                Piece(shop, stripe, i * .28f, 1.25f, -.48f, .282f, .16f, 1.08f).localEulerAngles = new Vector3(-16, 0, 0);
                Piece(shop, stripe, i * .28f, 1.04f, -.98f, .282f, .24f, .095f);
                Ball(shop, i % 3 == 0 ? "95CA54" : fruit, i * .22f, .77f, -.69f, .235f);
            }
        }

        void Warehouse(float x, string color)
        {
            var house = Group(tray, "Gudang", x, .03f, 2.45f);
            Piece(house, "F3D49C", 0, .56f, 0, 1.75f, 1.12f, 1.43f);
            Piece(house, "755043", 0, .44f, -.73f, 1.15f, .86f, .05f);
            for (int i = -1; i <= 1; i += 2)
                Piece(house, color, 0, 1.28f, .48f * i, 2, .18f, 1.12f).localEulerAngles = new Vector3(i * 24, 0, 0);
            Piece(house, Cream, 0, .91f, -.76f, 1.21f, .16f, .13f);
        }

        Transform Person(float x, float z, string color)
        {
            Transform person = Group(tray, "Warga", x, .1f, z);
            Piece(person, color, 0, .23f, 0, .37f, .21f, .37f, PrimitiveType.Cylinder);
            Ball(person, "F5B57F", 0, .58f, 0, .48f);
            Piece(person, color, 0, .76f, 0, .51f, .09f, .51f, PrimitiveType.Cylinder);
            Piece(person, color, 0, .71f, .21f, .39f, .06f, .25f);
            for (int side = -1; side <= 1; side += 2)
                Ball(person, Ink, side * .09f, .61f, -.224f, .063f);
            return person;
        }

        void Awake()
        {
            Desk();
            tray = Group(transform, "Pasar Pagi", 0, 0, 0);
            tray.localEulerAngles = new Vector3(0, 13, 0);
            tray.localScale = new Vector3(.965f, 1, 1);
            Piece(tray, "764937", 0, -.42f, 0, 11.85f, .4f, 7.7f);
            Piece(tray, "F5BC79", 0, -.23f, 0, 11.95f, .16f, 7.8f);
            Piece(tray, "9CCB75", 0, -.08f, 0, 11.65f, .19f, 7.52f);
            Piece(tray, "F3D299", .35f, .025f, 0, 10.86f, .04f, 1.67f);
            Piece(tray, "EFCB91", 0, .042f, 0, 1.75f, .035f, 7.5f);
            Piece(tray, "EFCB91", -2.15f, .036f, .98f, 4, .03f, 1.52f);
            for (int i = -3; i <= 3; i++)
                Piece(tray, Cream, 4.28f, .058f, i * .21f, .59f, .02f, .105f);

            Warehouse(-3.73f, Green);
            Warehouse(-1.6f, "427FA0");
            Kiosk(1.78f, 2.04f, Red, Honey);
            Kiosk(3.86f, 2.04f, "278EB3", Red);
            Kiosk(-3.7f, -2.03f, Honey, Red);
            Kiosk(-1.61f, -2.03f, "EA7585", "FFA5AB");
            Kiosk(1.8f, -2.03f, Green, Honey);
            foreach (var pos in new[] {(-5.23f, 2.92f), (-5.34f, 1.72f), (-5.31f, -1.6f),
                (-4.84f, -3f), (5.19f, 2.95f), (5.18f, 1.71f), (3.68f, -2.39f), (4.8f, -2.87f)})
                Tree(pos.Item1, pos.Item2, .96f);

            for (int i = -1; i <= 1; i += 2)
                Piece(tray, Red, 5.13f, .82f, i * 1.04f, .25f, 1.64f, .25f);
            Piece(tray, Red, 5.13f, 1.7f, 0, .52f, .22f, 2.78f);
            Piece(tray, Cream, 5.13f, 1.47f, 0, .36f, .25f, 1.45f);
            Piece(tray, Wood, 3.71f, .55f, -.77f, .1f, 1, .1f);
            arrow = Group(tray, "Panah", 3.71f, 1.02f, -.77f);
            arrow.localScale = Vector3.one * 1.17f;
            Piece(arrow, Honey, 0, 0, 0, .85f, .31f, .1f);
            Piece(arrow, Honey, .39f, 0, 0, .35f, .35f, .11f).localEulerAngles = new Vector3(0, 0, 45);
            for (int side = -1; side <= 1; side += 2)
            {
                Piece(arrow, Ink, .28f, 0, side * .06f, .27f, .056f, .018f);
                Piece(arrow, Ink, .42f, .05f, side * .07f, .16f, .06f, .018f).localEulerAngles = new Vector3(0, 0, -40);
                Piece(arrow, Ink, .42f, -.05f, side * .07f, .16f, .06f, .018f).localEulerAngles = new Vector3(0, 0, 40);
            }
            spare = Piece(tray, Green, 4.29f, .34f, -.91f, .71f, .49f, .17f).gameObject;

            rani = Person(Patrol.x, Patrol.z, "B94F43");
            damar = Person(Workshop.x, Workshop.z, "2A7377");
            seno = Person(Post.x, Post.z, "4F6384");
            visitors = Person(4.41f, .37f, Red).gameObject;
            courier = Person(4.39f, -.31f, Green).gameObject;
            Person(-2.42f, .3f, "595DB2");
            Person(-1.95f, .23f, "FA8899").localScale = Vector3.one * .73f;
            Person(1.72f, .42f, "E59737");
            Person(-.22f, 1.93f, Honey);
            queue = Person(-1.23f, -.1f, "E57951").gameObject;
            cart = Group(tray, "Troli", .3f, .12f, 0);
            Piece(cart, Ink, 0, .2f, 0, .94f, .11f, .61f);
            Piece(cart, Honey, 0, .48f, 0, .83f, .47f, .54f);
            Piece(cart, Cream, 0, .48f, 0, .11f, .5f, .56f);
            Ball(cart, Ink, -.3f, .11f, -.25f, .25f);
            Ball(cart, Ink, .3f, .11f, -.25f, .25f);
            delivery = Person(-3.89f, .89f, Green).gameObject;
            crates = Group(tray, "Tiga peti", -2.52f, .08f, 1.07f).gameObject;
            for (int i = -1; i <= 1; i++)
            {
                Piece(crates.transform, Wood, i * .67f, .31f, 0, .62f, .58f, .59f);
                Piece(crates.transform, Cream, i * .67f, .31f, 0, .09f, .6f, .61f);
            }
        }

        public void Present(MorningShift shift)
        {
            int count = shift.Decisions.Length;
            bool log = shift.Screen == MorningShift.Phase.Log;
            arrow.localEulerAngles = new Vector3(0, count == 0 ? 0 : 180, 0);
            spare.SetActive(count > 0 && shift.GateOfficer == "Rani");
            delivery.SetActive(shift.Rerouted);
            visitors.SetActive(count != 3 || shift.Visitors);
            courier.SetActive(count == 3 && !shift.Visitors);
            crates.SetActive(log);
            queue.SetActive(shift.ReportNumber == 2 && count == 1);
            cart.gameObject.SetActive(shift.ReportNumber == 2);
            cartTarget = new Vector3(.3f, .12f, 0);
            if (count == 2)
                cartTarget = shift.Rerouted ? new Vector3(-2.55f, .12f, 1.08f) : new Vector3(3, .12f, 0);
            raniTarget = Destination(shift, "Rani", Patrol);
            damarTarget = Destination(shift, "Damar", Workshop);
            senoTarget = Destination(shift, "Pak Seno", Post);
            if (count == 0)
            {
                rani.localPosition = Patrol;
                damar.localPosition = Workshop;
                seno.localPosition = Post;
                cart.localPosition = cartTarget;
            }
        }

        static Vector3 Destination(MorningShift shift, string person, Vector3 home)
        {
            return shift.Assignment(person) switch
            {
                MorningShift.Station.Gate => Gate,
                MorningShift.Station.Aisle => Aisle,
                _ => home
            };
        }

        void Update()
        {
            float distance = 5.5f * Time.deltaTime;
            rani.localPosition = Vector3.MoveTowards(rani.localPosition, raniTarget, distance);
            damar.localPosition = Vector3.MoveTowards(damar.localPosition, damarTarget, distance);
            seno.localPosition = Vector3.MoveTowards(seno.localPosition, senoTarget, distance);
            cart.localPosition = Vector3.MoveTowards(cart.localPosition, cartTarget, distance);
        }

        void OnDestroy()
        {
            foreach (var material in colors.Values)
                Destroy(material);
        }
    }
}
