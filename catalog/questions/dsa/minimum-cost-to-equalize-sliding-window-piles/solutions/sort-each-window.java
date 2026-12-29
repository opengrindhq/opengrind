import java.util.Arrays;

class Solution {
    public int[] minCostWindows(int[] heights, int k) {
        int[] result = new int[heights.length - k + 1];
        int middle = (k - 1) / 2;
        for (int start = 0; start < result.length; start++) {
            int[] window = Arrays.copyOfRange(heights, start, start + k);
            Arrays.sort(window);
            int level = window[middle];
            int cost = 0;
            for (int height : window) {
                cost += Math.abs(height - level);
            }
            result[start] = cost;
        }
        return result;
    }
}
