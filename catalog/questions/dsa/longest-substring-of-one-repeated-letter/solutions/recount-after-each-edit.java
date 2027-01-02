class Solution {
    public int[] longestRepeating(String s, String queryCharacters, int[] queryIndices) {
        char[] chars = s.toCharArray();
        int n = chars.length;
        int[] answers = new int[queryIndices.length];
        for (int q = 0; q < queryIndices.length; q++) {
            chars[queryIndices[q]] = queryCharacters.charAt(q);
            int start = 0; // where the run being read began
            int longest = 0;
            int longestStart = 0, longestEnd = 0;
            for (int j = 0; j < n; j++) {
                if (j > 0 && chars[j] != chars[j - 1]) start = j;
                if (j - start + 1 > longest) {
                    longest = j - start + 1;
                    longestStart = start;
                    longestEnd = j;
                }
            }
            answers[q] = longest;
        }
        return answers;
    }
}
