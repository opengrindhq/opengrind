class Solution {
    public int maxThreeSum(String digits) {
        int n = digits.length();
        int window = 0;
        for (int i = 0; i < 3; i++) window += digits.charAt(i) - '0';
        int best = window;
        for (int i = 3; i < n; i++) {
            window += (digits.charAt(i) - '0') - (digits.charAt(i - 3) - '0');
            best = Math.max(best, window);
        }
        return best;
    }
}
