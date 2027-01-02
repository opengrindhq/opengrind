class Solution {
    public List<String> getLongestSubsequence(String[] words, int[] groups) {
        int[] best = new int[words.length];
        int[] before = new int[words.length];
        int end = 0;
        for (int i = 0; i < words.length; i++) {
            best[i] = 1;
            before[i] = -1;
            for (int j = 0; j < i; j++) {
                if (groups[j] != groups[i] && best[j] + 1 > best[i]) {
                    best[i] = best[j] + 1;
                    before[i] = j;
                }
            }
            if (best[i] > best[end]) end = i;
        }
        List<String> picked = new ArrayList<>();
        while (end != -1) {
            picked.add(words[end]);
            end = before[end];
        }
        Collections.reverse(picked);
        return picked;
    }
}
