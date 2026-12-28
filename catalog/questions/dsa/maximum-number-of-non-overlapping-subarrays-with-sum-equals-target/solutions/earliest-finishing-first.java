class Solution {
    public int maxNonOverlapping(int[] nums, int target) {
        Set<Long> seen = new HashSet<>();
        seen.add(0L);
        long total = 0;
        int count = 0;
        for (int x : nums) {
            total += x;
            long need = total - target;
            if (seen.contains(need)) {
                count++;
                seen.clear();
            }
            seen.add(total);
        }
        return count;
    }
}
