class Solution {
    public String shortestCompletingWord(String licensePlate, String[] words) {
        int[] need = new int[26]; // how many of each letter the plate has
        for (int i = 0; i < licensePlate.length(); i++) {
            char letter = Character.toLowerCase(licensePlate.charAt(i));
            if (letter >= 'a' && letter <= 'z') {
                need[letter - 'a']++;
            }
        }
        String best = null;
        for (String word : words) {
            // Only a strictly shorter word can replace the best, so the first word of each length wins.
            boolean shorter = best == null || word.length() < best.length();
            if (!shorter) {
                continue;
            }
            int[] have = new int[26]; // how many of each letter this word has
            for (int i = 0; i < word.length(); i++) {
                have[word.charAt(i) - 'a']++;
            }
            boolean completes = true;
            for (int i = 0; i < 26; i++) {
                if (have[i] < need[i]) {
                    completes = false;
                    break;
                }
            }
            if (completes) {
                best = word;
            }
        }
        return best;
    }
}
