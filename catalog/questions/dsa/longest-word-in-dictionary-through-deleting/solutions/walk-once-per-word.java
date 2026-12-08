class Solution {
    public String findLongestWord(String s, String[] dictionary) {
        String best = "";
        for (String word : dictionary) {
            if (word.length() < best.length() || (word.length() == best.length() && word.compareTo(best) >= 0)) continue;
            // Walk s once, matching the word's letters in order.
            int i = 0;
            for (int k = 0; k < s.length(); k++) {
                if (i < word.length() && s.charAt(k) == word.charAt(i)) i++;
            }
            if (i == word.length()) best = word;
        }
        return best;
    }
}
