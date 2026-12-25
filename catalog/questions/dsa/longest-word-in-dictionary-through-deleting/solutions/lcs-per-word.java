class Solution {
    public String findLongestWord(String s, String[] dictionary) {
        String best = "";
        for (String word : dictionary) {
            // A table of common subsequence lengths between s and the word.
            int[] prev = new int[word.length() + 1];
            for (char letter : s.toCharArray()) {
                int[] cur = new int[word.length() + 1];
                for (int j = 1; j <= word.length(); j++) {
                    char target = word.charAt(j - 1);
                    if (letter == target) {
                        cur[j] = prev[j - 1] + 1;
                    } else {
                        cur[j] = Math.max(prev[j], cur[j - 1]);
                    }
                }
                prev = cur;
            }
            boolean made = prev[word.length()] == word.length();
            if (made && (word.length() > best.length() || (word.length() == best.length() && word.compareTo(best) < 0))) best = word;
        }
        return best;
    }
}
