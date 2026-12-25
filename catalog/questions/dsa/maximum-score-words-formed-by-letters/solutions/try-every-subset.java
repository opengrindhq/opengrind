class Solution {
    public int maxScoreWords(String[] words, char[] letters, int[] score) {
        int[] available = new int[26];
        for (char ch : letters) {
            available[ch - 'a']++;
        }
        int n = words.length;
        int best = 0;
        for (int mask = 0; mask < (1 << n); mask++) { // each bit of mask says whether one word is written
            int[] need = new int[26];
            int total = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    for (char ch : words[i].toCharArray()) {
                        need[ch - 'a']++;
                        total += score[ch - 'a'];
                    }
                }
            }
            boolean fits = true;
            for (int k = 0; k < 26; k++) {
                if (need[k] > available[k]) {
                    fits = false;
                }
            }
            if (fits) {
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
