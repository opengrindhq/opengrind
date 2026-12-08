class Solution {
    public int maxProfit(int length, int[] price) {
        long[] best = new long[length + 1];
        for (int size = 1; size <= length; size++) {
            for (int k = 1; k <= size; k++)
                best[size] = Math.max(best[size], price[k - 1] + best[size - k]);
        }
        return (int) best[length];
    }
}
