class Solution {
    public int maxAbsoluteSum(int[] nums) {
        int total = 0, highest = 0, lowest = 0, gap = 0;
        for (int x : nums) {
            total += x;
            highest = Math.max(highest, total);
            lowest = Math.min(lowest, total);
            gap = highest - lowest;
        }
        return gap;
    }
}
