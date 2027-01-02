class Solution {
    public int minOperations(int[] nums) {
        int[] left = nums.clone();
        int adds = 0, doublings = 0;
        while (largest(left) > 0) {
            // A doubling leaves every entry even, so an odd entry was added to since. Undo that add.
            int[] even = left.clone();
            for (int i = 0; i < even.length; i++) {
                int odd = even[i] & 1;
                adds += odd;
                even[i] -= odd;
            }
            left = even;
            if (largest(even) > 0) {
                // Every entry is even, so undo one doubling of the whole array.
                for (int i = 0; i < left.length; i++) left[i] /= 2;
                doublings++;
            }
        }
        return adds + doublings;
    }

    private int largest(int[] values) {
        int best = values[0];
        for (int x : values) best = Math.max(best, x);
        return best;
    }
}
