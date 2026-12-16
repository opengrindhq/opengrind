class Solution {
    public String minWindow(String s, String t) {
        int bestStart = 0, bestLen = Integer.MAX_VALUE;
        for (int start = 0; start < s.length(); start++) {
            int[] need = new int[128]; // above zero: copies this piece still lacks
            for (char ch : t.toCharArray()) {
                need[ch]++;
            }
            int missing = t.length();
            for (int end = start; end < s.length(); end++) {
                char ch = s.charAt(end);
                if (need[ch] > 0) {
                    missing--;
                }
                need[ch]--;
                if (missing == 0) {
                    // The first complete end is the shortest piece for this start.
                    int length = end - start + 1;
                    if (length < bestLen) {
                        bestStart = start;
                        bestLen = length;
                    }
                    break;
                }
            }
        }
        return bestLen == Integer.MAX_VALUE ? "" : s.substring(bestStart, bestStart + bestLen);
    }
}
