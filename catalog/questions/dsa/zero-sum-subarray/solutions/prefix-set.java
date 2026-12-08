class Solution {
    public boolean hasZeroSumSubarray(int[] nums) {
        Set<Long> seen = new HashSet<>();
        seen.add(0L);
        long total = 0;
        for (int x : nums) {
            total += x;
            if (seen.contains(total)) return true;
            seen.add(total);
        }
        return false;
    }
}
