class Solution {
    public String mergeAlternately(String word1, String word2) {
        StringBuilder out = new StringBuilder();
        int longer = Math.max(word1.length(), word2.length());
        for (int i = 0; i < longer; i++) {
            if (i < word1.length()) out.append(word1.charAt(i));
            if (i < word2.length()) out.append(word2.charAt(i));
        }
        return out.toString();
    }
}
