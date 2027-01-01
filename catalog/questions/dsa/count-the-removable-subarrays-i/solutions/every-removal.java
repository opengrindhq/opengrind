class Solution {
    public int incremovableSubarrayCount(int[] nums) {
        int n = nums.length;
        int count = 0;
        // Take out nums[l..r] for every l and r, join the rest, and check that it rises all the way.
        for (int l = 0; l < n; l++) {
            int found = 0;
            for (int r = l; r < n; r++) {
                int[] rest = new int[n - (r - l + 1)];
                int size = 0;
                for (int i = 0; i < l; i++) rest[size++] = nums[i];
                for (int i = r + 1; i < n; i++) rest[size++] = nums[i];
                boolean rises = true;
                for (int i = 1; i < size; i++) {
                    if (rest[i - 1] >= rest[i]) {
                        rises = false;
                        break;
                    }
                }
                if (rises) found++;
            }
            count += found;
        }
        return count;
    }
}
