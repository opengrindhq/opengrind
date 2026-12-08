class Solution {
    public int minBlockCopiesToMakeKPeriodic(String word, int k) {
        Map<String, Integer> counts = new HashMap<>();
        for (int i = 0; i < word.length(); i += k) {
            counts.merge(word.substring(i, i + k), 1, Integer::sum);
        }
        int most = 0;
        for (int c : counts.values()) most = Math.max(most, c);
        return word.length() / k - most;
    }
}
