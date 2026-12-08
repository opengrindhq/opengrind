class Solution {
    public List<String> getWordsInLongestSubsequence(String[] words, int[] groups) {
        // best[i] is the length of the longest valid chain that ends at word i. before[i] is the word just before it.
        int n = words.length;
        int[] best = new int[n];
        int[] before = new int[n];
        for (int i = 0; i < n; i++) {
            best[i] = 1;
            before[i] = -1;
            for (int j = 0; j < i; j++) {
                if (best[j] + 1 > best[i] && groups[j] != groups[i] && oneLetterApart(words[j], words[i])) {
                    best[i] = best[j] + 1;
                    before[i] = j;
                }
            }
        }
        int end = 0;
        for (int i = 1; i < n; i++) {
            if (best[i] > best[end]) end = i;
        }
        List<String> picked = new ArrayList<>();
        for (int at = end; at != -1; at = before[at]) picked.add(0, words[at]);
        return picked;
    }

    private static boolean oneLetterApart(String a, String b) {
        if (a.length() != b.length()) return false;
        int diff = 0;
        for (int k = 0; k < a.length(); k++) {
            if (a.charAt(k) != b.charAt(k) && ++diff > 1) return false;
        }
        return diff == 1;
    }
}
