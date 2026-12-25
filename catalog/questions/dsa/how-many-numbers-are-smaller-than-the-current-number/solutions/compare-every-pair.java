class Solution {
    public int[] smallerNumbersThanCurrent(int[] nums) {
        int[] answer = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            int smaller = 0;
            for (int y : nums) {
                if (y < x) {
                    smaller++;
                }
            }
            answer[i] = smaller;
        }
        return answer;
    }
}
