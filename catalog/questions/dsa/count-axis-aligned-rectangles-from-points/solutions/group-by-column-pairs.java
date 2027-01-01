class Solution {
    public int countRectangles(int[][] points) {
        Map<Integer, List<Integer>> columns = new HashMap<>();
        for (int[] p : points) columns.computeIfAbsent(p[0], k -> new ArrayList<>()).add(p[1]);
        // How many columns have a point at both heights, for each pair (low, high).
        Map<Long, Integer> pairCounts = new HashMap<>();
        for (List<Integer> ys : columns.values()) {
            Collections.sort(ys);
            for (int i = 0; i < ys.size(); i++) {
                for (int j = i + 1; j < ys.size(); j++) {
                    int low = ys.get(i), high = ys.get(j);
                    // Heights are at most 10000, so this number is different for every pair.
                    long key = (long) low * 10001 + high;
                    pairCounts.merge(key, 1, Integer::sum);
                }
            }
        }
        long total = 0;
        for (int shared : pairCounts.values()) {
            // Any two of the columns that share these heights make a rectangle.
            long rectangles = (long) shared * (shared - 1) / 2;
            total += rectangles;
        }
        return (int) total;
    }
}
