class Solution {
    public int findBestValue(int[] arr, int target) {
        int largest = 0;
        for (int a : arr) largest = Math.max(largest, a);
        int bestValue = 0;
        long bestGap = -1;
        for (int value = 0; value <= largest; value++) {
            long total = 0;
            for (int a : arr) total += Math.min(a, value);
            long gap = Math.abs(total - target);
            if (bestGap < 0 || gap < bestGap) {
                bestValue = value;
                bestGap = gap;
            }
        }
        return bestValue;
    }
}
