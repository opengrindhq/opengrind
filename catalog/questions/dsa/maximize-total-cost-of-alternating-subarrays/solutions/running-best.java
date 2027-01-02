class Solution {
    public long maximumTotalCost(int[] nums) {
        long bestEven = 0;                   // best head start among the even cuts
        long bestOdd = Long.MIN_VALUE / 4;   // no odd cut yet
        long alt = 0;                        // running sum with signs + - + - from index 0
        long best = 0;
        for (int i = 0; i < nums.length; i++) {
            alt += i % 2 == 0 ? (long) nums[i] : -(long) nums[i];
            long fromEven = alt + bestEven;
            long fromOdd = bestOdd - alt;
            best = Math.max(fromEven, fromOdd);
            int cut = i + 1;
            if (cut % 2 == 0) {
                long headStart = best - alt;
                bestEven = Math.max(bestEven, headStart);
            } else {
                long headStart = best + alt;
                bestOdd = Math.max(bestOdd, headStart);
            }
        }
        return best;
    }
}
