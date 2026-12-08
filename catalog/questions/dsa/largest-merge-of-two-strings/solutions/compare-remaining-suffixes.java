class Solution {
    public String largestMerge(String word1, String word2) {
        int i = 0, j = 0;
        StringBuilder merged = new StringBuilder();
        while (i < word1.length() && j < word2.length()) {
            // The next letter comes from whichever remaining string is larger as a whole.
            if (word1.substring(i).compareTo(word2.substring(j)) > 0) merged.append(word1.charAt(i++));
            else merged.append(word2.charAt(j++));
        }
        merged.append(word1.substring(i));
        merged.append(word2.substring(j));
        return merged.toString();
    }
}
