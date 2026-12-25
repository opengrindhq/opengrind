class Solution {
    public int maxPower(String s) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            int end = start;
            while (end < s.length() && s.charAt(end) == s.charAt(start)) {
                end++;
            }
            int length = end - start;
            best = Math.max(best, length);
        }
        return best;
    }
}
