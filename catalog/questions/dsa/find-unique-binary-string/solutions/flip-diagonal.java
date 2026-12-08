class Solution {
    public String findDifferentBinaryString(String[] nums) {
        StringBuilder answer = new StringBuilder();
        for (int i = 0; i < nums.length; i++) {
            // Bit i is the opposite of bit i of nums[i], so the answer differs from every string in nums.
            answer.append(nums[i].charAt(i) == '0' ? '1' : '0');
        }
        return answer.toString();
    }
}
