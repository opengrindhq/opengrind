class Solution {
    public int minimumRecolors(String blocks, int k) {
        int n = blocks.length();
        int best = k;
        for (int start = 0; start + k <= n; start++) {
            int whites = 0;  // every block of this window, from scratch
            for (int i = start; i < start + k; i++) {
                if (blocks.charAt(i) == 'W') whites++;
            }
            best = Math.min(best, whites);
        }
        return best;
    }
}
