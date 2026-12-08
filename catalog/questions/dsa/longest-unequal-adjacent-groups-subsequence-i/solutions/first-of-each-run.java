class Solution {
    public List<String> getLongestSubsequence(String[] words, int[] groups) {
        List<String> picked = new ArrayList<>();
        picked.add(words[0]);
        for (int i = 1; i < words.length; i++) {
            if (groups[i] != groups[i - 1]) picked.add(words[i]);
        }
        return picked;
    }
}
