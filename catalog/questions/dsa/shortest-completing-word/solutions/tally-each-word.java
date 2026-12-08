class Solution {
    public String shortestCompletingWord(String licensePlate, String[] words) {
        int[] need = new int[26];
        for (char ch : licensePlate.toLowerCase().toCharArray()) {
            if (ch >= 'a' && ch <= 'z') {
                need[ch - 'a']++;
            }
        }
        String best = null;
        for (String word : words) {
            // Only a strictly shorter word can replace the answer, so the first word of each length wins.
            if (best != null && word.length() >= best.length()) {
                continue;
            }
            int[] have = new int[26];
            for (char ch : word.toCharArray()) {
                have[ch - 'a']++;
            }
            boolean ok = true;
            for (int i = 0; i < 26; i++) {
                if (have[i] < need[i]) {
                    ok = false;
                    break;
                }
            }
            if (ok) {
                best = word;
            }
        }
        return best;
    }
}
