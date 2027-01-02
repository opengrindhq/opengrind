class Solution {
    public List<String> getLongestSubsequence(String[] words, int[] groups) {
        List<String> picked = new ArrayList<>();
        picked.add(words[0]);
        for (int i = 1; i < words.length; i++) {
            int previous = groups[i - 1];
            int current = groups[i];
            if (current != previous) picked.add(words[i]);
        }
        return picked;
    }
}
