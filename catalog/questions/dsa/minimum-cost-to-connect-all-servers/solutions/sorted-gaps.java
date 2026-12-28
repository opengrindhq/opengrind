import java.util.Arrays;

class Solution {
    public int minConnectCost(int[] servers) {
        int[] ordered = servers.clone();
        Arrays.sort(ordered);
        int total = 0;
        for (int i = 1; i < ordered.length; i++) {
            int left = ordered[i - 1], right = ordered[i];
            int gap = right - left;  // one link must cross from left to right
            total += gap;
        }
        return total;
    }
}
