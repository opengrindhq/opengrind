import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int minArraySum(int[] nums, int k, int op1, int op2) {
        final int INF = Integer.MAX_VALUE;
        // best[a][b]: the smallest sum so far after a halvings and b subtractions have been used.
        int[][] best = new int[op1 + 1][op2 + 1];
        for (int[] row : best) Arrays.fill(row, INF);
        best[0][0] = 0;
        for (int idx = 0; idx < nums.length; idx++) {
            int x = nums[idx];
            int half = (x + 1) / 2;
            // Each option: {halvings used, subtractions used, the value left at this position}.
            List<int[]> options = new ArrayList<>();
            options.add(new int[]{0, 0, x});
            options.add(new int[]{1, 0, half});
            int both = INF;
            if (x >= k) {
                int lower = x - k;
                options.add(new int[]{0, 1, lower});
                both = Math.min(both, (lower + 1) / 2);
            }
            if (half >= k) both = Math.min(both, half - k);
            if (both != INF) options.add(new int[]{1, 1, both});

            int[][] nextBest = new int[op1 + 1][op2 + 1];
            for (int[] row : nextBest) Arrays.fill(row, INF);
            // After idx values, at most idx halvings and idx subtractions have been used.
            for (int a = 0; a <= Math.min(op1, idx); a++) {
                for (int b = 0; b <= Math.min(op2, idx); b++) {
                    int cur = best[a][b];
                    if (cur == INF) continue;
                    for (int[] option : options) {
                        int halvings = option[0], subtractions = option[1], value = option[2];
                        int na = a + halvings, nb = b + subtractions;
                        if (na <= op1 && nb <= op2) {
                            int total = cur + value;
                            nextBest[na][nb] = Math.min(nextBest[na][nb], total);
                        }
                    }
                }
            }
            best = nextBest;
        }
        int answer = INF;
        for (int[] row : best) for (int v : row) answer = Math.min(answer, v);
        return answer;
    }
}
