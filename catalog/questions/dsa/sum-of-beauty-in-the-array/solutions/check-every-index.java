class Solution {
    public int sumOfBeauties(int[] nums) {
        int n = nums.length;
        int total = 0;
        for (int i = 1; i < n - 1; i++) {
            int x = nums[i];
            boolean aboveBefore = true;
            for (int j = 0; j < i && aboveBefore; j++) {
                aboveBefore = nums[j] < x;
            }
            boolean belowAfter = aboveBefore;
            for (int j = i + 1; j < n && belowAfter; j++) {
                belowAfter = x < nums[j];
            }
            int score = 0;
            if (aboveBefore && belowAfter) {
                score = 2;
            } else if (nums[i - 1] < x && x < nums[i + 1]) {
                score = 1;
            }
            total += score;
        }
        return total;
    }
}
