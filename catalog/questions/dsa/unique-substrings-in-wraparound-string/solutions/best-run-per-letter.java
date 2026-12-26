class Solution {
    public int findSubstringInWraparoundString(String s) {
        // best[c]: the longest valid run that ends with letter c, over everything read so far.
        int[] best = new int[26];
        int run = 0;
        int previous = -1;
        for (int i = 0; i < s.length(); i++) {
            int letter = s.charAt(i) - 'a';
            if (previous >= 0 && (letter - previous + 26) % 26 == 1) {
                run++;
            } else {
                run = 1;
            }
            int known = best[letter];
            best[letter] = Math.max(known, run);
            previous = letter;
        }
        int total = 0;
        for (int b : best) {
            total += b;
        }
        return total;
    }
}
