class Solution {
    public int highestSubstringCost(String s, String chars, int[] vals) {
        int[] custom = new int[26];
        boolean[] listed = new boolean[26];
        for (int i = 0; i < chars.length(); i++) {
            custom[chars.charAt(i) - 'a'] = vals[i];
            listed[chars.charAt(i) - 'a'] = true;
        }
        int running = 0, best = 0;
        for (int i = 0; i < s.length(); i++) {
            int letter = s.charAt(i) - 'a';
            int cost = listed[letter] ? custom[letter] : letter + 1;
            // A negative running cost would only lower the next piece, so start fresh from zero instead.
            int carried = Math.max(running, 0);
            running = carried + cost;
            best = Math.max(best, running);
        }
        return best;
    }
}
