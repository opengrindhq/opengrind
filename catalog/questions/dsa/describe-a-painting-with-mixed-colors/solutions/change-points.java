class Solution {
    public List<List<Long>> splitPainting(int[][] segments) {
        // change[x]: how the sum of the colors covering the number line changes when it reaches position x.
        TreeMap<Integer, Long> change = new TreeMap<>();
        for (int[] s : segments) {
            change.merge(s[0], (long) s[2], Long::sum);
            change.merge(s[1], -(long) s[2], Long::sum);
        }
        List<Integer> points = new ArrayList<>(change.keySet());
        List<List<Long>> painting = new ArrayList<>();
        long total = 0;
        // The set of colors cannot change between two neighbouring change points, so each gap between them is one piece.
        for (int i = 0; i + 1 < points.size(); i++) {
            total += change.get(points.get(i));
            if (total > 0) {
                painting.add(Arrays.asList((long) points.get(i), (long) points.get(i + 1), total));
            }
        }
        return painting;
    }
}
