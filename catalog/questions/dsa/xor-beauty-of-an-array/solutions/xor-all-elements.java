class Solution {
    public int xorBeauty(int[] nums) {
        int answer = 0;
        for (int x : nums) {
            answer ^= x;
        }
        return answer;
    }
}
