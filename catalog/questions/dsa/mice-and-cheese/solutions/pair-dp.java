class Solution {
    public int miceAndCheese(int[] reward1, int[] reward2, int k) {
        final int NEG = -1000000000; // far below any real total, which is at most 100,000,000
        // best[j]: the best total so far when exactly j cheeses went to the first mouse.
        int[] best = new int[k + 1];
        Arrays.fill(best, NEG);
        best[0] = 0;
        for (int cheese = 0; cheese < reward1.length; cheese++) {
            int a = reward1[cheese], b = reward2[cheese];
            // Go down through j, so best[j - 1] is still from before this cheese.
            for (int j = k; j >= 0; j--) {
                int first = j > 0 ? best[j - 1] + a : NEG;
                int second = best[j] + b;
                int kept = Math.max(first, second);
                best[j] = kept;
            }
        }
        return best[k];
    }
}
