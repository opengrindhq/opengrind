class Solution {
    public int reductionOperations(int[] nums) {
        // Make the moves exactly as the statement describes, one at a time.
        nums = nums.clone();
        int moves = 0;
        while (true) {
            int largest = nums[0];
            int smallest = nums[0];
            int i = 0;
            for (int j = 1; j < nums.length; j++) {
                if (nums[j] > largest) {
                    largest = nums[j];
                    i = j;
                }
                smallest = Math.min(smallest, nums[j]);
            }
            if (smallest == largest) {
                return moves;
            }
            int nextValue = smallest;
            for (int v : nums) {
                if (v < largest) {
                    nextValue = Math.max(nextValue, v);
                }
            }
            nums[i] = nextValue;
            moves++;
        }
    }
}
