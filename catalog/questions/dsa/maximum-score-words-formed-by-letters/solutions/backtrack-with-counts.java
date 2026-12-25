class Solution {
    public int maxScoreWords(String[] words, char[] letters, int[] score) {
        int[] available = new int[26];
        for (char ch : letters) {
            available[ch - 'a']++;
        }
        int[] best = new int[1];
        walk(words, score, available, 0, 0, best);
        return best[0];
    }

    private void walk(String[] words, int[] score, int[] available, int start, int total, int[] best) {
        best[0] = Math.max(best[0], total);
        for (int j = start; j < words.length; j++) {
            List<Integer> used = new ArrayList<>();
            boolean fits = true;
            int gained = 0;
            for (char ch : words[j].toCharArray()) {
                int k = ch - 'a';
                available[k]--;
                used.add(k);
                gained += score[k];
                if (available[k] < 0) { // this letter has run out
                    fits = false;
                    break;
                }
            }
            int reached = total + gained;
            if (fits) {
                walk(words, score, available, j + 1, reached, best);
            }
            for (int k : used) { // give the letters back
                available[k]++;
            }
        }
    }
}
