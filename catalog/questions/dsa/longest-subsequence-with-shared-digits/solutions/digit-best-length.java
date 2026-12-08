class Solution {
    public int longestSharedDigits(int[] nums) {
        int[] bestEnding = new int[10];
        int answer = 0;
        for (int x : nums) {
            String digits = String.valueOf(x);
            int length = 1;
            for (char c : digits.toCharArray()) {
                length = Math.max(length, 1 + bestEnding[c - '0']);
            }
            for (char c : digits.toCharArray()) {
                bestEnding[c - '0'] = Math.max(bestEnding[c - '0'], length);
            }
            answer = Math.max(answer, length);
        }
        return answer;
    }
}
