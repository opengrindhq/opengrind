class Solution {
    public int maxVowels(String s, int k) {
        int count = 0;
        for (int i = 0; i < k; i++) count += isVowel(s.charAt(i)) ? 1 : 0;
        int best = count;
        for (int i = k; i < s.length(); i++) {
            count += isVowel(s.charAt(i)) ? 1 : 0;
            count -= isVowel(s.charAt(i - k)) ? 1 : 0;
            best = Math.max(best, count);
        }
        return best;
    }

    private static boolean isVowel(char c) {
        return "aeiou".indexOf(c) >= 0;
    }
}
