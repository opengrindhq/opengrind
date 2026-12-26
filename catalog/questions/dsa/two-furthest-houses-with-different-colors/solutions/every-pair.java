class Solution {
    public int maxDistance(int[] colors) {
        int n = colors.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            int widest = 0;
            for (int j = i + 1; j < n; j++) {
                if (colors[i] != colors[j]) {
                    widest = j - i;
                    best = Math.max(best, widest);
                }
            }
        }
        return best;
    }
}
