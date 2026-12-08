class Solution {
    public int minStartValue(int[] nums) {
        int total = 0;
        int lowest = 0;
        for (int value : nums) {
            total += value;
            lowest = Math.min(lowest, total);
        }
        return 1 - lowest;
    }
}
