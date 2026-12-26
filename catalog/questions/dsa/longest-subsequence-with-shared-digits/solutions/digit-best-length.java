class Solution {
    public int longestSharedDigits(int[] nums) {
        // bestEnding[d]: the longest chain so far that ends in a number containing the digit d.
        int[] bestEnding = new int[10];
        int answer = 0;
        for (int x : nums) {
            String digits = String.valueOf(x);
            // Read every slot of x before writing any, so x never follows itself.
            int before = 0;
            for (char c : digits.toCharArray()) {
                before = Math.max(before, bestEnding[c - '0']);
            }
            int length = before + 1;
            for (char c : digits.toCharArray()) {
                bestEnding[c - '0'] = Math.max(bestEnding[c - '0'], length);
            }
            answer = Math.max(answer, length);
        }
        return answer;
    }
}
