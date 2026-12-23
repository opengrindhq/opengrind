class Solution {
    public int longestSubstringAtMostK(String s, int k) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            int fits = 0;
            for (int end = start; end < s.length(); end++) {
                int length = end - start + 1;
                Set<Character> piece = new HashSet<>();
                for (char ch : s.substring(start, end + 1).toCharArray()) piece.add(ch);
                int distinct = piece.size();
                if (distinct <= k) fits = length;
            }
            best = Math.max(best, fits);
        }
        return best;
    }
}
