class Solution {
    private static boolean isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }

    public int[] vowelStrings(String[] words, int[][] queries) {
        // running[i] is how many of the words before index i count.
        int[] running = new int[words.length + 1];
        for (int i = 0; i < words.length; i++) {
            char first = words[i].charAt(0);
            char last = words[i].charAt(words[i].length() - 1);
            int adds = isVowel(first) && isVowel(last) ? 1 : 0;
            running[i + 1] = running[i] + adds;
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            int upToR = running[r + 1];
            int beforeL = running[l];
            answers[q] = upToR - beforeL;
        }
        return answers;
    }
}
