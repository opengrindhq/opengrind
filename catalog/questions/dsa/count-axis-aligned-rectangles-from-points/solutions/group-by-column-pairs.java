class Solution {
    public int countRectangles(int[][] points) {
        Map<Integer, List<Integer>> columns = new HashMap<>();
        for (int[] p : points) columns.computeIfAbsent(p[0], k -> new ArrayList<>()).add(p[1]);
        Map<Long, Integer> pairCounts = new HashMap<>();
        for (List<Integer> ys : columns.values()) {
            Collections.sort(ys);
            for (int i = 0; i < ys.size(); i++)
                for (int j = i + 1; j < ys.size(); j++) {
                    long key = (long) ys.get(i) * 10001 + ys.get(j);
                    pairCounts.merge(key, 1, Integer::sum);
                }
        }
        long total = 0;
        for (int c : pairCounts.values()) total += (long) c * (c - 1) / 2;
        return (int) total;
    }
}
