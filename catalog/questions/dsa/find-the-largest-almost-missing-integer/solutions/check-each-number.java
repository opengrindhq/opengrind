class Solution {
    public int largestInteger(int[] nums, int k) {
        int best = -1;
        for (int x : nums) {
            // Look through every window for x. A window holding several copies still counts once.
            int windows = 0;
            for (int start = 0; start + k <= nums.length; start++) {
                boolean found = false;
                for (int i = start; i < start + k; i++) if (nums[i] == x) found = true;
                if (found) windows++;
            }
            if (windows == 1 && x > best) best = x;
        }
        return best;
    }
}
