class Solution {
    public int highestSubstringCost(String s, String chars, int[] vals) {
        int[] custom = new int[26];
        boolean[] listed = new boolean[26];
        for (int i = 0; i < chars.length(); i++) {
            custom[chars.charAt(i) - 'a'] = vals[i];
            listed[chars.charAt(i) - 'a'] = true;
        }
        int best = 0;  // the empty piece
        for (int start = 0; start < s.length(); start++) {
            int total = 0;
            for (int end = start; end < s.length(); end++) {
                int letter = s.charAt(end) - 'a';
                int cost = listed[letter] ? custom[letter] : letter + 1;
                total += cost;  // the piece from start to end
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
