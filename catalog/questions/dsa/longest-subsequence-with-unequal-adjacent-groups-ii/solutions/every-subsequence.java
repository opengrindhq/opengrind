import java.util.ArrayList;
import java.util.List;

class Solution {
    public List<String> getWordsInLongestSubsequence(String[] words, int[] groups) {
        int n = words.length;
        List<Integer> longest = new ArrayList<>();
        // Each bit of mask says whether that word is picked.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) {
                    picked.add(i);
                }
            }
            boolean valid = true;
            for (int k = 1; k < picked.size(); k++) {
                int a = picked.get(k - 1), b = picked.get(k);
                if (groups[a] == groups[b] || !oneLetterApart(words[a], words[b])) {
                    valid = false;
                    break;
                }
            }
            if (valid && picked.size() > longest.size()) {
                longest = picked;
            }
        }
        List<String> answer = new ArrayList<>();
        for (int i : longest) {
            answer.add(words[i]);
        }
        return answer;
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
