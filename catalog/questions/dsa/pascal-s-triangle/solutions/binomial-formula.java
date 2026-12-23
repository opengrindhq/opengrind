import java.util.ArrayList;
import java.util.List;

class Solution {
    public List<List<Integer>> generate(int numRows) {
        List<List<Integer>> rows = new ArrayList<>();
        for (int i = 0; i < numRows; i++) {
            List<Integer> row = new ArrayList<>();
            for (int j = 0; j <= i; j++) {
                int ways = comb(i, j);  // the ways to choose j items from i
                row.add(ways);
            }
            rows.add(row);
        }
        return rows;
    }

    private int comb(int i, int j) {
        int ways = 1;
        int picks = Math.min(j, i - j);  // choosing j items leaves out i - j, so take the smaller count
        for (int k = 1; k <= picks; k++) {
            ways = ways * (i - picks + k) / k;  // always divides exactly, and fits an int up to 30 rows
        }
        return ways;
    }
}
