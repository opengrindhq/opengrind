class Solution {
    public int[] largestAfterWindowSort(int[] order, int window) {
        int n = order.length;
        int bestStart = 0, bestDrop = -1;
        for (int start = 0; start + window <= n; start++) {
            // The first position sorting this block would lower, or n if the block is already in order.
            int drop = n;
            int smallest = order[start + window - 1];
            for (int i = start + window - 2; i >= start; i--) {
                if (order[i] > smallest) drop = i;
                else smallest = order[i];
            }
            // On a tie the earlier start stays: its block ends sooner.
            if (drop > bestDrop) {
                bestStart = start;
                bestDrop = drop;
            }
        }
        int[] result = order.clone();
        Arrays.sort(result, bestStart, bestStart + window);
        return result;
    }
}
