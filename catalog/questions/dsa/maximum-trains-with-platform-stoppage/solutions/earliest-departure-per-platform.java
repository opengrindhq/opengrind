class Solution {
    public int maxStoppages(int[][] trains, int platforms) {
        List<List<int[]>> byPlatform = new ArrayList<>();
        for (int p = 0; p <= platforms; p++) {
            byPlatform.add(new ArrayList<>());
        }
        for (int[] t : trains) {
            byPlatform.get(t[2]).add(new int[]{t[1], t[0]});
        }
        int total = 0;
        for (List<int[]> pairs : byPlatform) {
            pairs.sort((x, y) -> Integer.compare(x[0], y[0]));
            int lastEnd = -1;
            for (int[] p : pairs) {
                if (p[1] >= lastEnd) {
                    total++;
                    lastEnd = p[0];
                }
            }
        }
        return total;
    }
}
