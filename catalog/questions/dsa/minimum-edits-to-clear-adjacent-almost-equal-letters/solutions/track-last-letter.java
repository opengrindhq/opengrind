import java.util.Arrays;

class Solution {
    public int removeAlmostEqualCharacters(String word) {
        // best[c]: the fewest changes so far when this position ends up as the letter c.
        int[] best = new int[26];
        Arrays.fill(best, 1);
        best[word.charAt(0) - 'a'] = 0;
        for (int i = 1; i < word.length(); i++) {
            int own = word.charAt(i) - 'a';
            int[] next = new int[26];
            for (int c = 0; c < 26; c++) {
                // The letter before, p, must not clash with c. Keeping the word's own letter is free.
                int cheapest = Integer.MAX_VALUE;
                for (int p = 0; p < 26; p++) {
                    if (Math.abs(p - c) > 1) cheapest = Math.min(cheapest, best[p]);
                }
                next[c] = cheapest + (c == own ? 0 : 1);
            }
            best = next;
        }
        return Arrays.stream(best).min().getAsInt();
    }
}
