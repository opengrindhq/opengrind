class Solution {
    public long minimumReplacement(int[] nums) {
        long ops = 0;
        long limit = nums[nums.length - 1];
        for (int i = nums.length - 2; i >= 0; i--) {
            long x = nums[i];
            if (x <= limit) {
                limit = x;
            } else {
                long parts = 1;
                long largest = x;
                while (largest > limit) {
                    parts++;
                    // Cut x evenly: its largest piece is x / parts, rounded up.
                    largest = (x + parts - 1) / parts;
                }
                long cuts = parts - 1;
                ops += cuts;
                long smallest = x / parts;
                limit = smallest;
            }
        }
        return ops;
    }
}
