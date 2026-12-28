class Solution {
    public String largestMerge(String word1, String word2) {
        int i = 0, j = 0;
        StringBuilder merged = new StringBuilder();
        while (i < word1.length() && j < word2.length()) {
            // What is left of each word. The larger one, as a whole string, gives the next letter.
            String rest1 = word1.substring(i);
            String rest2 = word2.substring(j);
            if (rest1.compareTo(rest2) > 0) merged.append(word1.charAt(i++));
            else merged.append(word2.charAt(j++));
        }
        String leftover = word1.substring(i) + word2.substring(j);
        merged.append(leftover);
        return merged.toString();
    }
}
