class Solution {
    public int equalSubstring(String s, String t, int maxCost) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            int total = 0;
            for (int end = start; end < s.length(); end++) {
                int cost = Math.abs(s.charAt(end) - t.charAt(end));
                total += cost;
                if (total > maxCost) break;
                int length = end - start + 1;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
