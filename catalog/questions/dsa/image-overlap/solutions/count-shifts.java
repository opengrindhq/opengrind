class Solution {
    public int largestOverlap(int[][] img1, int[][] img2) {
        List<int[]> black1 = new ArrayList<>(), black2 = new ArrayList<>();
        for (int r = 0; r < img1.length; r++)
            for (int c = 0; c < img1[r].length; c++)
                if (img1[r][c] == 1) black1.add(new int[]{r, c});
        for (int r = 0; r < img2.length; r++)
            for (int c = 0; c < img2[r].length; c++)
                if (img2[r][c] == 1) black2.add(new int[]{r, c});
        HashMap<Integer, Integer> slides = new HashMap<>();
        int best = 0;
        for (int[] a : black1) {
            int r1 = a[0], c1 = a[1];
            for (int[] b : black2) {
                int r2 = b[0], c2 = b[1];
                // The one slide that puts the first cell on top of the second.
                int dr = r2 - r1, dc = c2 - c1;
                // One number for the pair (dr, dc). Both lie between -29 and 29, so no two slides share a key.
                int key = (dr + 64) * 128 + (dc + 64);
                int count = slides.merge(key, 1, Integer::sum);
                best = Math.max(best, count);
            }
        }
        return best;
    }
}
