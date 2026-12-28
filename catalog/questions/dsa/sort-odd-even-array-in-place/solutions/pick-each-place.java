class Solution {
    private boolean goesBefore(int a, int b) {
        if (a % 2 != b % 2) return a % 2 == 1; // an odd value goes before an even one
        return a % 2 == 1 ? a > b : a < b;
    }

    public void sortOddEven(int[] nums) {
        for (int place = 0; place < nums.length; place++) {
            int best = place;
            for (int j = place + 1; j < nums.length; j++) {
                if (goesBefore(nums[j], nums[best])) best = j;
            }
            int t = nums[place];
            nums[place] = nums[best];
            nums[best] = t;
        }
    }
}
