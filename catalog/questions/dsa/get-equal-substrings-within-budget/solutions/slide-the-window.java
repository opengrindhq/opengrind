class Solution {
    public int equalSubstring(String s, String t, int maxCost) {
        int left = 0;
        int total = 0;
        int best = 0;
        for (int right = 0; right < s.length(); right++) {
            total += Math.abs(s.charAt(right) - t.charAt(right));
            while (total > maxCost) {
                total -= Math.abs(s.charAt(left) - t.charAt(left));
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
