class Solution {
    public int maxSumWithLengthBounds(int[] profit, int low, int high) {
        int n = profit.length;
        int best = Integer.MIN_VALUE;
        for (int start = 0; start < n; start++) {
            for (int length = low; length <= high; length++) {
                if (start + length > n) break;
                int total = 0;
                for (int day = start; day < start + length; day++) total += profit[day];
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
