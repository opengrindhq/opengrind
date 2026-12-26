class Solution {
    public int maxDistance(int[] colors) {
        int n = colors.length;
        int best = 0;
        for (int j = n - 1; j >= 0; j--) {
            if (colors[j] != colors[0]) {
                int gap = j;
                best = Math.max(best, gap);
                break;
            }
        }
        for (int i = 0; i < n; i++) {
            if (colors[i] != colors[n - 1]) {
                int gap = n - 1 - i;
                best = Math.max(best, gap);
                break;
            }
        }
        return best;
    }
}
