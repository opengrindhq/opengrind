class Solution {
    public int maxTwoDigit(String s) {
        int best = 0;
        for (int i = 0; i + 1 < s.length(); i++) {
            best = Math.max(best, (s.charAt(i) - '0') * 10 + (s.charAt(i + 1) - '0'));
        }
        return best;
    }
}
