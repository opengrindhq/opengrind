class Solution {
    public int largestOverlap(int[][] img1, int[][] img2) {
        List<int[]> black1 = new ArrayList<>(), black2 = new ArrayList<>();
        for (int r = 0; r < img1.length; r++)
            for (int c = 0; c < img1[r].length; c++)
                if (img1[r][c] == 1) black1.add(new int[]{r, c});
        for (int r = 0; r < img2.length; r++)
            for (int c = 0; c < img2[r].length; c++)
                if (img2[r][c] == 1) black2.add(new int[]{r, c});
        // A slide that lines up one black cell from each picture is the difference between their positions.
        HashMap<Integer, Integer> slides = new HashMap<>();
        int best = 0;
        for (int[] a : black1) {
            for (int[] b : black2) {
                int key = (b[0] - a[0] + 64) * 128 + (b[1] - a[1] + 64);
                int count = slides.merge(key, 1, Integer::sum);
                best = Math.max(best, count);
            }
        }
        return best;
    }
}
