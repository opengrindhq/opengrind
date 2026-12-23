class Solution {
    public String longestCommonPrefix(String[] strs) {
        String first = strs[0];
        for (int i = 0; i < first.length(); i++) {
            char letter = first.charAt(i);
            for (int row = 0; row < strs.length; row++) {
                String word = strs[row];
                // This word has ended, or it has another letter here: no longer answer can work.
                if (i >= word.length() || word.charAt(i) != letter) {
                    return first.substring(0, i);
                }
            }
        }
        return first;
    }
}
