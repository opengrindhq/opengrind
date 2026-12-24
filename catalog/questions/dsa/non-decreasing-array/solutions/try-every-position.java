class Solution {
    public boolean checkPossibility(int[] nums) {
        int n = nums.length;
        for (int skip = 0; skip < n; skip++) {
            int[] rest = new int[n - 1];
            for (int j = 0; j < n - 1; j++) {
                rest[j] = j < skip ? nums[j] : nums[j + 1];
            }
            int drop = -1;
            for (int j = 0; j + 1 < rest.length; j++) {
                if (rest[j] > rest[j + 1]) {
                    drop = j;
                    break;
                }
            }
            if (drop == -1) {
                return true;
            }
        }
        return false;
    }
}
