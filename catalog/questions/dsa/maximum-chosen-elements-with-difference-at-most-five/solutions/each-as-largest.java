class Solution {
    public int maxChosen(int[] heights) {
        int best = 0;
        for (int largest : heights) {
            // The chosen values must lie between lowest and largest.
            int lowest = largest - 5;
            int count = 0;
            for (int height : heights) {
                if (lowest <= height && height <= largest) count++;
            }
            best = Math.max(best, count);
        }
        return best;
    }
}
