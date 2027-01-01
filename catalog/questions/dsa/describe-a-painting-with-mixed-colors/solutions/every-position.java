class Solution {
    public List<List<Long>> splitPainting(int[][] segments) {
        int lastEnd = 0;
        for (int[] s : segments) lastEnd = Math.max(lastEnd, s[1]);
        List<List<Long>> painting = new ArrayList<>();
        List<Integer> before = new ArrayList<>(); // the colors on the spot just to the left
        // Spot x is the stretch from x to x + 1. Ask every segment whether it covers it.
        for (int x = 1; x < lastEnd; x++) {
            List<Integer> mixed = new ArrayList<>();
            long total = 0;
            for (int[] s : segments) {
                if (s[0] <= x && x < s[1]) {
                    mixed.add(s[2]);
                    total += s[2];
                }
            }
            if (!mixed.isEmpty() && mixed.equals(before)) {
                painting.get(painting.size() - 1).set(1, (long) x + 1); // the very same colors: the piece grows
            } else if (!mixed.isEmpty()) {
                painting.add(Arrays.asList((long) x, (long) x + 1, total));
            }
            before = mixed;
        }
        return painting;
    }
}
