class Solution {
    public int minOperations(int[] nums) {
        int n = nums.length;
        Set<Integer> values = new HashSet<>();  // a repeat can't stay, so each value counts once
        for (int value : nums) values.add(value);
        int best = 0;
        // Try each value as the smallest one kept, and count every value inside the run that starts there.
        for (int low : values) {
            int high = low + n - 1;
            int kept = 0;
            for (int value : values) {
                if (low <= value && value <= high) kept++;
            }
            best = Math.max(best, kept);
        }
        return n - best;
    }
}
