class Solution {
    public int maxVowels(String s, int k) {
        int best = 0;
        for (int start = 0; start + k <= s.length(); start++) {
            int count = 0;  // every letter of this window, from scratch
            for (int j = start; j < start + k; j++) count += isVowel(s.charAt(j)) ? 1 : 0;
            best = Math.max(best, count);
        }
        return best;
    }

    private static boolean isVowel(char c) {
        return "aeiou".indexOf(c) >= 0;
    }
}
