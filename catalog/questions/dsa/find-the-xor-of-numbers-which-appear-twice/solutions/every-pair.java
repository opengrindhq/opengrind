class Solution {
    public int xorOfDuplicates(int[] nums) {
        int answer = 0;
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            int twin = -1;
            for (int j = i + 1; j < nums.length; j++) {
                if (nums[j] == value) {
                    twin = j;
                }
            }
            if (twin != -1) {
                answer ^= value;
            }
        }
        return answer;
    }
}
