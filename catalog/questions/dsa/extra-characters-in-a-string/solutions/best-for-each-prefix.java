class Solution {
    public int minExtraChar(String s, String[] dictionary) {
        Set<String> words = new HashSet<>(Arrays.asList(dictionary));
        int n = s.length();
        int[] fewest = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            fewest[i] = fewest[i - 1] + 1;
            for (int start = 0; start < i; start++) {
                if (words.contains(s.substring(start, i))) {
                    fewest[i] = Math.min(fewest[i], fewest[start]);
                }
            }
        }
        return fewest[n];
    }
}
