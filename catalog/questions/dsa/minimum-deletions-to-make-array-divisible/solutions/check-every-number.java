class Solution {
    public int minOperations(int[] nums, int[] numsDivide) {
        // Smallest value first: to keep a value as the smallest one, everything before it must be deleted.
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int deleted = 0;
        for (int value : ordered) {
            int passed = 0;
            for (int target : numsDivide) {
                int left = target % value;
                if (left != 0) break;
                passed++;
            }
            if (passed == numsDivide.length) return deleted;
            deleted++;
        }
        return -1;
    }
}
