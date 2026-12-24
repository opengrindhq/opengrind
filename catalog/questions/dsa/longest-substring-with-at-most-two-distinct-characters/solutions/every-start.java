class Solution {
    public int longestTwoDistinct(String s) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            Set<Character> seen = new HashSet<>();
            int length = 0;
            for (int end = start; end < s.length(); end++) {
                char ch = s.charAt(end);
                seen.add(ch);
                if (seen.size() > 2) break;
                length = end - start + 1;
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
