class Solution {
    public String findDifferentBinaryString(String[] nums) {
        StringBuilder answer = new StringBuilder();
        for (int i = 0; i < nums.length; i++) {
            char bit = nums[i].charAt(i);
            // The opposite bit makes the answer differ from nums[i] at position i.
            char opposite = bit == '0' ? '1' : '0';
            answer.append(opposite);
        }
        return answer.toString();
    }
}
