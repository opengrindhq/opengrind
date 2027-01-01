class Solution {
    public List<List<Long>> splitPainting(int[][] segments) {
        // change[x]: how the sum of the colors covering the number line changes when it reaches position x.
        TreeMap<Integer, Long> change = new TreeMap<>();
        for (int[] s : segments) {
            change.merge(s[0], (long) s[2], Long::sum);
            change.merge(s[1], -(long) s[2], Long::sum);
        }
        List<Map.Entry<Integer, Long>> points = new ArrayList<>(change.entrySet());
        List<List<Long>> painting = new ArrayList<>();
        long total = 0;
        // The set of colors cannot change between two neighbouring points, so each stretch between them is one piece or bare.
        for (int i = 0; i + 1 < points.size(); i++) {
            int left = points.get(i).getKey(), right = points.get(i + 1).getKey();
            long delta = points.get(i).getValue();
            total += delta;
            if (total > 0) painting.add(Arrays.asList((long) left, (long) right, total));
        }
        return painting;
    }
}
