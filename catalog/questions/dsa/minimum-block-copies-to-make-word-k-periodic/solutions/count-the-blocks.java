class Solution {
    public int minBlockCopiesToMakeKPeriodic(String word, int k) {
        Map<String, Integer> counts = new HashMap<>();
        for (int i = 0; i < word.length(); i += k) {
            String block = word.substring(i, i + k);
            int count = counts.getOrDefault(block, 0) + 1;
            counts.put(block, count);
        }
        // Keep the blocks that hold the most common text. Every other block is overwritten once.
        int most = 0;
        for (int c : counts.values()) most = Math.max(most, c);
        int total = word.length() / k;
        return total - most;
    }
}
