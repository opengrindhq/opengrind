class Solution {
    public int minExtraChar(String s, String[] dictionary) {
        Set<String> words = new HashSet<>(Arrays.asList(dictionary));
        int n = s.length();
        int[] fewest = new int[n + 1];  // fewest[i]: the fewest extra letters in the first i letters of s
        for (int i = 1; i <= n; i++) {
            int leave = fewest[i - 1] + 1;  // leave the last letter over
            fewest[i] = leave;
            for (int start = 0; start < i; start++) {
                String piece = s.substring(start, i);  // or end with a word
                if (words.contains(piece)) {
                    int take = fewest[start];
                    fewest[i] = Math.min(fewest[i], take);
                }
            }
        }
        return fewest[n];
    }
}
