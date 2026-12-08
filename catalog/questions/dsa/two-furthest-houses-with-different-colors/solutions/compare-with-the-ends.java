class Solution {
    public int maxDistance(int[] colors) {
        int n = colors.length;
        int best = 0;
        for (int j = n - 1; j >= 0; j--) {
            if (colors[j] != colors[0]) {
                best = Math.max(best, j);
                break;
            }
        }
        for (int i = 0; i < n; i++) {
            if (colors[i] != colors[n - 1]) {
                best = Math.max(best, n - 1 - i);
                break;
            }
        }
        return best;
    }
}
