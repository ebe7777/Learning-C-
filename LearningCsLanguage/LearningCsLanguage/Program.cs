using System.Numerics;

namespace LearningCsLanguage
{

    //internal class Program
    //{


    //    ////全域變數
    //    //static int g_int;

    //    //static void Main(string[] args)
    //    //{
    //    //    //練習1 宣告函數與賦值
    //    //    /*
    //    //        //宣告變數
    //    //        int number1;
    //    //        float float1;
    //    //        string username;

    //    //        //賦值
    //    //        number1 = 10;
    //    //        float1 = 3.33f;
    //    //        username = "20261228";
    //    //        g_int = 100;

    //    //        //標準串流
    //    //        Console.WriteLine(number1);
    //    //        Console.WriteLine(float1);
    //    //        Console.WriteLine(username);
    //    //        Console.WriteLine(g_int2);
    //    //    */

    //    //    //練習2 在console中輸入值再輸出
    //    //    /*
    //    //        //2-1 以下的過程 無法 判斷使用者輸入值是否型態正確，可能會導致程式出錯
    //    //        ///Console.Readline取得值==>取得的會是string
    //    //        string myVal;
    //    //        Console.WriteLine("a1.輸入要顯示的值");
    //    //        myVal = Console.ReadLine();
    //    //        Console.WriteLine("a2.你輸入的值是:" + myVal);
    //    //        ///取得的型態的類別會是type,不能直接WriteLine;要轉為string    
    //    //        string myValType;
    //    //        myValType = myVal.GetType().ToString();
    //    //        Console.WriteLine("b.你輸入的值是:" + myVal + ",型態是" + myValType);

    //    //        ///將取得的值轉為int並做計算後WriteLine
    //    //        int myIntVal;
    //    //        myIntVal =Convert.ToInt32(myVal);
    //    //        myIntVal = myIntVal + 1;
    //    //        Console.WriteLine("c.你輸的值+1後等於" + myIntVal);
    //    //        ///判斷 "將取得的值轉為int並做計算後是否大於10",接著WriteLine
    //    //        if(myIntVal > 10)
    //    //        {
    //    //            Console.WriteLine("d.輸入的值+1後大於10");
    //    //        }
    //    //        else
    //    //        {
    //    //            Console.WriteLine("d.輸入的值+1後小於等於10");
    //    //        }

    //    //    */

    //    //    /*
    //    //        //2-2 以下的過程 會 判斷使用者輸入值是否型態正確，確保不會導致程式出錯
    //    //        ///Console.Readline取得值==>取得的會是string
    //    //        string myVal;
    //    //        Console.WriteLine("a.輸入要顯示的值");
    //    //        myVal = Console.ReadLine();
    //    //        ///將取得的值轉為int並做計算後WriteLine
    //    //        bool myBool;
    //    //        int myIntVal;
    //    //        ///測試是否可轉換為指定型態，如果式則將該值轉換並丟入指定變數
    //    //        myBool = Int32.TryParse(myVal, out myIntVal);
    //    //        if (myBool == true)
    //    //        {
    //    //            Console.WriteLine("b.你輸的值是" + myIntVal+ "，是整數");
    //    //        }
    //    //        else
    //    //        {
    //    //            Console.WriteLine("b.你輸的值不是整數");
    //    //        }
    //    //    */
    //    //    /*
    //    //        //練習3 for迴圈
    //    //        ///3-1 for迴圈
    //    //        for (int i = 0;i<=100;i = i + 1)
    //    //        {
    //    //            Console.WriteLine(i);
    //    //        }
    //    //    */
    //    //}

    //    ////另一個函示
    //    //static void Sub()
    //    //{
    //    //    g_int = 101;
    //    //}

    //    //練習4-建立class並引用，將來要使用Revit的族群會是類似的概念
    //    /*
    //    class Door
    //    {
    //        public float heig;
    //        public float thin;
    //        public float weig;

    //    }
    //    static void Main(string[] args)
    //    {
    //        Door door1 = new Door();
    //        door1.heig = 1.1f;
    //        door1.weig = 2.2f;
    //        door1.thin = 3.3f;

    //        Console.WriteLine("門高="+door1.heig);
    //        Console.WriteLine("門重=" + door1.weig);
    //        Console.WriteLine("門厚=" + door1.thin);
    //    }
    //    */           
    //}

    //以下和上面要分開,以上解開註解時，下方不可以解開;反之亦然
    /////////////////////////////////////////////////////////////////////////////////

    //練習5-建立class並引用，並控制屬性的範圍不讓使用者隨意改變

    //class Door
    //{
    //    private float heig;

    //    public void SetHeig(float inputHeig)
    //    {
    //        //限定不能大於800
    //        if (inputHeig > 800)
    //        {
    //            inputHeig = 800;
    //            Console.WriteLine("高最高為800,已將輸入直改為800");
    //        }
    //        heig = inputHeig;
    //    }
    //    public float getHeig()
    //    {
    //        return heig;
    //    }
    //}

    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        float heig;
    //        bool myBool;
    //        string myVal;
    //        Console.WriteLine("輸入高度");
    //        myVal = Console.ReadLine();
    //        myBool = float.TryParse(myVal, out heig);

    //        Door door1 = new Door();
    //        door1.SetHeig(heig);
    //        heig = door1.getHeig();
    //        Console.WriteLine("輸入高度調整為" + heig);
    //    }
    //}
    //以下和上面要分開,以上解開註解時，下方不可以解開;反之亦然
    /////////////////////////////////////////////////////////////////////////////////

    //練習6-同練習5,但door的方式改成C#獨有的 get set
    class Door
    {
        private float heig;

        public float Heig
        {
            get {return heig;}
            set
            {
                if(value > 800) { value = 800; }
                heig = value;
            }

        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            float heig;
            bool myBool;
            string myVal;
            Console.WriteLine("輸入高度");
            myVal = Console.ReadLine();
            myBool = float.TryParse(myVal, out heig);

            Door door1 = new Door();
            door1.Heig = heig;
            Console.WriteLine("輸入高度調整為" + door1.Heig);
        }
    }
}