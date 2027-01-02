import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public List<String> getWordsInLongestSubsequence(String[] words, int[] groups) {
        int n = words.length;
        // best[i] is the length of the longest valid chain that ends at word i.
        // prev[i] is the position of the word just before it in that chain, or -1.
        int[] best = new int[n];
        int[] prev = new int[n];
        int end = 0, endBest = 0;
        for (int i = 0; i < n; i++) {
            // Of the earlier words that may come right before word i, find the one with the longest chain.
            int before = -1, beforeBest = 0;
            for (int j = 0; j < i; j++) {
                if (groups[j] != groups[i] && oneLetterApart(words[j], words[i])) {
                    if (best[j] > beforeBest) {
                        before = j;
                        beforeBest = best[j];
                    }
                }
            }
            best[i] = beforeBest + 1;
            prev[i] = before;
            if (best[i] > endBest) {
                end = i;
                endBest = best[i];
            }
        }
        // Walk back from the end of the longest chain.
        List<String> picked = new ArrayList<>();
        for (int at = end; at != -1; at = prev[at]) {
            picked.add(words[at]);
        }
        Collections.reverse(picked);
        return picked;
    }

    private static boolean oneLetterApart(String a, String b) {
        if (a.length() != b.length()) return false;
        int diff = 0;
        for (int k = 0; k < a.length(); k++) {
            if (a.charAt(k) != b.charAt(k)) {
                diff++;
                if (diff > 1) return false;
            }
        }
        return diff == 1;
    }
}
