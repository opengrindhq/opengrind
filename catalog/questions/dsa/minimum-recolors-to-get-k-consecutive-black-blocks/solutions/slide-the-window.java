class Solution {
    public int minimumRecolors(String blocks, int k) {
        int n = blocks.length();
        int whites = 0;
        for (int i = 0; i < k; i++) {
            if (blocks.charAt(i) == 'W') whites++;
        }
        int best = whites;
        for (int i = k; i < n; i++) {
            char entering = blocks.charAt(i);
            char leaving = blocks.charAt(i - k);
            if (entering == 'W') whites++;
            if (leaving == 'W') whites--;
            best = Math.min(best, whites);
        }
        return best;
    }
}
