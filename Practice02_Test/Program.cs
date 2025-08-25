//省略 .NETライブラリの呼び出し
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//省略 名前空間の宣言
//namespace Practice02_Test
//{
//////省略 クラス宣言
//////internal class Program
//////{
//////////省略 エントリーポイント Mainメソッドの宣言
//////////static void Main(string[] args)
//////////{

//[配列の宣言]
//おみくじの中身
string[] omikuji = { "0大吉", "1中吉", "2吉", "3小吉", "4凶", "5大凶" };
//何回引いたかのカウント omikujiの配置と連動
int[] count = new int[6];

//ランダムを取得する能力のある変数rand
Random rand = new Random();
//変数randが引いたランダム値を格納しておくresult
int result;

//永久ループの判断
bool endLoop = false;



while (true)
{
    //終了するかどうか
    if (endLoop)
    {
        break; //ループを強制終了
    }

    //100回繰り返しおみくじを引く
    for (int i = 0; i < 100; i++)
    {
        result = rand.Next(0, 6); //変数randにランダム値(0 - 5)をひかせる
        count[result]++; //結果をカウント
        Console.WriteLine(omikuji[result]); //その時の結果を表示
    }

    //配列count 各おみくじの回数を繰り返し表示
    for (int i = 0; i < count.Length; i++)
    {
        Console.WriteLine(omikuji[i] + "の数は" + count[i] + "でした。");
    }

    //一番多く引いたおみくじが何であったかを記録しておく（同率の場合は後から発覚した方を採用）
    int maxCount = 0; //最大の回数を記録
    int index = 0; //何番目のおみくじが該当なのかを記録(0:大吉, 1:中吉, 2:吉, 3:小吉, 4:凶, 5:大凶)

    for (int i = 0; i < count.Length; i++)
    {
        if (maxCount <= count[i])
        {
            maxCount = count[i];
            index = i;
        }
    }
    Console.WriteLine("一番多かったのは" + omikuji[index] + "で" + count[index] + "回でした！");


    //条件分岐でメッセージを変化
    //一番多かったおみくじの結果が何であったかによって締めのメッセージが変わる

    //[if文バージョン]
    if (index == 0) Console.WriteLine("よい一日になりそうですね！"); //大吉
    else if (index == 1) Console.WriteLine("そこそこよい一日になりそうですね！"); //中吉
    else if (index == 2) Console.WriteLine("まぁまぁよい一日になりそうですね！"); //吉
    else if (index == 3) Console.WriteLine("たぶんよい一日になりそうですね！"); //小吉
    else if (index == 4) Console.WriteLine("きっとよい一日になりそうですね！"); //凶
    else Console.WriteLine("逆によい一日になりそうですね！");//大凶

    //[switch文バージョン]
    switch (index)
    {
        case 0: //大吉
            Console.WriteLine("よい一日になりそうですね！");//大吉
            break;
        case 1: //中吉
            Console.WriteLine("そこそこよい一日になりそうですね！");
            break;
        case 2: //吉
            Console.WriteLine("まぁまぁよい一日になりそうですね！");
            break;
        case 3: //小吉
            Console.WriteLine("たぶんよい一日になりそうですね！");
            break;
        case 4://凶
            Console.WriteLine("きっとよい一日になりそうですね！");
            break;
        default://それ以外（大凶）
            Console.WriteLine("逆によい一日になりそうですね！");
            break;
    }


    //ループさせるかどうかの判断
    Console.Write("終了しますか？(終了→1 / 繰り返す→それ以外 を入力)：");
    string roop = Console.ReadLine();
    
    if (roop == "1")
    {
        endLoop = true;
        Console.WriteLine("終了します");
    }
    else
    {
        Console.WriteLine("もう一回繰り返します");
    }
}





//////////}
//////}
//}

