class Solution {
    public int minBlockCopiesToMakeKPeriodic(String word, int k) {
        List<String> blocks = new ArrayList<>();
        for (int i = 0; i < word.length(); i += k) {
            blocks.add(word.substring(i, i + k));
        }
        int best = blocks.size();
        for (String target : blocks) {
            // One copy for each block that does not hold the target text yet.
            int cost = 0;
            for (String block : blocks) {
                if (!block.equals(target)) cost++;
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
