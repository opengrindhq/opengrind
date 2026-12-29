import java.util.Arrays;

class Solution {
    public int[] minCostWindows(int[] heights, int k) {
        int[] result = new int[heights.length - k + 1];
        int middle = (k - 1) / 2;
        for (int start = 0; start < result.length; start++) {
            int[] window = Arrays.copyOfRange(heights, start, start + k);
            Arrays.sort(window);
            int level = window[middle];
            int[] moves = new int[k];
            int cost = 0;
            for (int i = 0; i < k; i++) {
                moves[i] = Math.abs(window[i] - level);
                cost += moves[i];
            }
            result[start] = cost;
        }
        return result;
    }
}
