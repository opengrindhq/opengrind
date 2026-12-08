import java.util.List;

class Solution {
    private static boolean isVowel(char c) {
        return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
    }

    public int[] vowelStrings(String[] words, int[][] queries) {
        // running[i] counts the qualifying words among the first i words.
        int[] running = new int[words.length + 1];
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            boolean counts = isVowel(word.charAt(0)) && isVowel(word.charAt(word.length() - 1));
            running[i + 1] = running[i] + (counts ? 1 : 0);
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            answers[q] = running[queries[q][1] + 1] - running[queries[q][0]];
        }
        return answers;
    }
}
