class Solution {
    public int longestNearMatch(String s, String t) {
        int n = s.length(), m = t.length();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int differ = 0;  // positions that differ so far, walking right from s[i] and t[j]
                int length = 0;  // letters matched from this pair of starts
                while (i + length < n && j + length < m) {
                    int a = i + length, b = j + length;  // the two positions compared now
                    boolean hard = isVowel(s.charAt(a)) != isVowel(t.charAt(b));  // a vowel against a consonant
                    if (s.charAt(a) != t.charAt(b)) {
                        differ++;
                    }
                    if (hard || differ == 2) {
                        break;
                    }
                    length++;
                }
                best = Math.max(best, length);
            }
        }
        return best;
    }

    private boolean isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }
}
