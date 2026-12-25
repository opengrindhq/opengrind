class Solution {
    private static boolean isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }

    public int[] vowelStrings(String[] words, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            int total = 0;
            for (int i = l; i <= r; i++) {
                char first = words[i].charAt(0);
                char last = words[i].charAt(words[i].length() - 1);
                boolean counts = isVowel(first) && isVowel(last);
                if (counts) total++;
            }
            answers[q] = total;
        }
        return answers;
    }
}
