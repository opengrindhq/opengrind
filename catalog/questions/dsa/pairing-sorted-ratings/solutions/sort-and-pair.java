class Solution {
    public int[][] pairRatings(int[] ratings) {
        int n = ratings.length;
        if (n % 2 == 1) return new int[][]{{-1}};
        int[] sorted = ratings.clone();
        Arrays.sort(sorted);
        int[][] out = new int[n / 2][2];
        for (int i = 0; i < n; i += 2) {
            out[i / 2][0] = sorted[i];
            out[i / 2][1] = sorted[i + 1];
        }
        return out;
    }
}
