class Solution {
    public int maxVowels(String s, int k) {
        int count = 0;  // the first window, counted once
        for (int i = 0; i < k; i++) count += isVowel(s.charAt(i)) ? 1 : 0;
        int best = count;
        for (int i = k; i < s.length(); i++) {
            int left = i - k;  // the letter that drops out of the window
            int entering = isVowel(s.charAt(i)) ? 1 : 0;
            int leaving = isVowel(s.charAt(left)) ? 1 : 0;
            count += entering - leaving;
            best = Math.max(best, count);
        }
        return best;
    }

    private static boolean isVowel(char c) {
        return "aeiou".indexOf(c) >= 0;
    }
}
