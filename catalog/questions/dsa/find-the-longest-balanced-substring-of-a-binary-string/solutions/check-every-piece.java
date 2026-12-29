class Solution {
    public int findTheLongestBalancedSubstring(String s) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            int longest = 0; // the longest balanced piece from this start
            for (int end = start + 1; end < s.length(); end += 2) {
                int length = end - start + 1;
                int half = length / 2;
                String piece = s.substring(start, end + 1);
                if (piece.equals("0".repeat(half) + "1".repeat(half))) longest = length;
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
