class Solution {
    public boolean canSortArray(int[] input) {
        int[] nums = input.clone();
        int n = nums.length;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i + 1 < n; i++) {
                int left = nums[i], right = nums[i + 1];
                int leftBits = Integer.bitCount(left), rightBits = Integer.bitCount(right);
                if (left > right && leftBits == rightBits) {
                    nums[i] = right;
                    nums[i + 1] = left;
                    changed = true;
                }
            }
        }
        for (int i = 0; i + 1 < n; i++) {
            if (nums[i] > nums[i + 1]) return false;
        }
        return true;
    }
}
