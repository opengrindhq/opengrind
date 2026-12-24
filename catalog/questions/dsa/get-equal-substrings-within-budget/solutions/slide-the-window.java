class Solution {
    public int equalSubstring(String s, String t, int maxCost) {
        int left = 0;
        int total = 0;
        int best = 0;
        for (int right = 0; right < s.length(); right++) {
            int cost = Math.abs(s.charAt(right) - t.charAt(right));
            total += cost;
            while (total > maxCost) {
                int dropped = Math.abs(s.charAt(left) - t.charAt(left));
                left++;
                total -= dropped;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
