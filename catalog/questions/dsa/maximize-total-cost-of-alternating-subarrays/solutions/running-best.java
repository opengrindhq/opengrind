class Solution {
    public long maximumTotalCost(int[] nums) {
        long bestEven = 0;
        long bestOdd = Long.MIN_VALUE / 4;
        long alt = 0;
        long best = 0;
        for (int i = 0; i < nums.length; i++) {
            long altNext = alt + (i % 2 == 0 ? nums[i] : -nums[i]);
            best = Math.max(altNext + bestEven, bestOdd - altNext);
            int j = i + 1;
            if (j % 2 == 0) bestEven = Math.max(bestEven, best - altNext);
            else bestOdd = Math.max(bestOdd, best + altNext);
            alt = altNext;
        }
        return best;
    }
}
