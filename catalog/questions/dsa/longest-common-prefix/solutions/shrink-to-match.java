class Solution {
    public String longestCommonPrefix(String[] strs) {
        String prefix = strs[0];
        for (int row = 1; row < strs.length; row++) {
            String word = strs[row];
            // Cut one letter at a time until this word starts with the candidate.
            while (!word.startsWith(prefix)) {
                prefix = prefix.substring(0, prefix.length() - 1);
            }
        }
        return prefix;
    }
}
