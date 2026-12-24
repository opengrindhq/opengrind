class Solution {
    public boolean checkPossibility(int[] nums) {
        boolean changed = false;
        int n = nums.length;
        for (int i = 0; i + 1 < n; i++) {
            int left = nums[i];
            int right = nums[i + 1];
            if (left <= right) {
                continue;
            }
            if (changed) {
                return false;
            }
            changed = true;
            // At an end of the list there is no neighbour, so nothing blocks that change.
            int before = i > 0 ? nums[i - 1] : right;
            int after = i + 2 < n ? nums[i + 2] : left;
            boolean canLower = before <= right;
            boolean canRaise = after >= left;
            if (!canLower && !canRaise) {
                return false;
            }
        }
        return true;
    }
}
