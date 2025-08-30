public class Solution {
    // 傳入棋盤大小n 返回所有解法
    // 外層List=總共幾種solution 內層List=棋盤橫列數
    public List<List<string>> NQueens(int n)
    {
        var solutions = new List<List<string>>();

        // 初始化n*n棋盤
        var chessboard = new char[n, n];

        //用二維陣列暫存棋盤狀態 .表示沒有放皇后
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                chessboard[i, j] = '.';

        Backtrace(0, n, new HashSet<int>(), new HashSet<int>(), new HashSet<int>(), chessboard, solutions);
        return solutions;
    }

    private void Backtrace(int row, int n,
                           HashSet<int> cols,
                        //    左上到右下的斜線
                           HashSet<int> UpLeftToLowRight,
                        //    右上到左下的斜線
                           HashSet<int> UpRightToLowLeft,
                        //    二維陣列棋盤
                           char[,] chessboard,
                           List<List<string>> solutions) 
    {
        // 當放完最後一個row
        if (row == n)
        {
            var solution = new List<string>();
            for (int i = 0; i < n; i++)
            {
                // 用來輸出solution的字串 Q...
                string rowStr = "";
                // ex. chessboard[0,0] = . chessboard[0,1] = Q
                // 把chessboard結果組合起來
                for (int j = 0; j < n; j++)
                    rowStr += chessboard[i, j];
                // 其中一種擺法solution
                solution.Add(rowStr);
            }
            // 所有擺法solutions
            solutions.Add(solution);
            return;
        }

        // 走訪同個row的每個col
        for (int col = 0; col < n; col++)
        {
            // ex. row=0 col=0
            // 左上到右下都是0
            int UpperLeftToLowerRight = row - col;
            // ex. row=1 col=1
            // 右上到左下都是2
            int UpperRightToLowerLeft = row + col;

            // 其中1個=true 表示位置會被放過的皇后攻擊 繼續找
            if (cols.Contains(col) || UpLeftToLowRight.Contains(UpperLeftToLowerRight) || UpRightToLowLeft.Contains(UpperRightToLowerLeft))
                continue;

            // 二維陣列 暫存棋盤狀態裡對應位置的.換成Q=放皇后
            chessboard[row, col] = 'Q';
            // 放置位置col和斜對角數值存入HashSet
            cols.Add(col);
            UpLeftToLowRight.Add(UpperLeftToLowerRight);
            UpRightToLowLeft.Add(UpperRightToLowerLeft);

            // recrusive
            // 1個row只放1個皇后
            Backtrace(row + 1, n, cols, UpLeftToLowRight, UpRightToLowLeft, chessboard, solutions);

            // 二維陣列 暫存棋盤狀態復原 嘗試其他解法
            chessboard[row, col] = '.';
            cols.Remove(col);
            UpLeftToLowRight.Remove(UpperLeftToLowerRight);
            UpRightToLowLeft.Remove(UpperRightToLowerLeft);
        }
    }

    // main function
    public static void Main(string[] args) {
        int n = 8;
        var solution = new Solution();
        var results = solution.NQueens(n);

        for (int i = 0; i < results.Count; i++) {
            Console.WriteLine($"// Solution {i + 1}");
            foreach (var row in results[i]) {
                Console.WriteLine(row);
            }
            Console.WriteLine();
        }
    }
}