class Solution {
    public int sumImbalanceNumbers(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int start = 0; start < n; start++) {
            boolean[] present = new boolean[n + 2];
            int distinct = 0;
            int adjacent = 0;
            for (int end = start; end < n; end++) {
                int value = nums[end];
                if (!present[value]) {
                    present[value] = true;
                    distinct++;
                    if (present[value - 1]) adjacent++;
                    if (present[value + 1]) adjacent++;
                }
                int gaps = distinct - 1 - adjacent;
                total += gaps;
            }
        }
        return (int) total;
    }
}
