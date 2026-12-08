import java.util.Arrays;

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
            int[][] options = {{0, 0, x}, {1, 0, half}, {0, 0, 0}, {0, 0, 0}};
            int count = 2;
            if (x >= k) options[count++] = new int[]{0, 1, x - k};
            int bothValue = INF;
            if (x >= k) bothValue = Math.min(bothValue, (x - k + 1) / 2);
            if (half >= k) bothValue = Math.min(bothValue, half - k);
            if (bothValue != INF) options[count++] = new int[]{1, 1, bothValue};

            int[][] next = new int[op1 + 1][op2 + 1];
            for (int[] row : next) Arrays.fill(row, INF);
            // After idx values, at most idx halvings and idx subtractions have been used.
            for (int a = 0; a <= Math.min(op1, idx); a++) {
                for (int b = 0; b <= Math.min(op2, idx); b++) {
                    int cur = best[a][b];
                    if (cur == INF) continue;
                    for (int o = 0; o < count; o++) {
                        int na = a + options[o][0], nb = b + options[o][1];
                        int value = cur + options[o][2];
                        if (na <= op1 && nb <= op2 && value < next[na][nb]) {
                            next[na][nb] = value;
                        }
                    }
                }
            }
            best = next;
        }
        int answer = INF;
        for (int[] row : best) for (int v : row) answer = Math.min(answer, v);
        return answer;
    }
}
