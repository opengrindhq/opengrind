class Solution {
    public int minimizeArrayValue(int[] nums) {
        long target = 0;
        while (true) {
            long total = 0;
            boolean fits = true;
            for (int size = 1; size <= nums.length; size++) {
                total += nums[size - 1];
                long room = target * size;  // the most the first `size` values may hold between them
                if (total > room) {
                    fits = false;
                    break;
                }
            }
            if (fits) return (int) target;
            target++;
        }
    }
}
