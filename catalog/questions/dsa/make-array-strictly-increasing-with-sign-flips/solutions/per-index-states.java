class Solution {
    private int[][] options(int x) {
        return new int[][]{{-x, 1}, {0, 0}, {x, 1}};
    }

    public int minMoves(int[] a) {
        final int unreachable = 1_000_000_000;
        // Each pair is a value the latest index can end on, with the fewest moves that get there.
        List<int[]> prev = Arrays.asList(options(a[0]));
        for (int i = 1; i < a.length; i++) {
            List<int[]> cur = new ArrayList<>();
            for (int[] option : options(a[i])) {
                int value = option[0], cost = option[1];
                int cheapest = unreachable;
                for (int[] p : prev) {
                    int end = p[0], spent = p[1];
                    if (end < value && spent < cheapest) cheapest = spent;
                }
                int moves = cheapest + cost;
                if (moves < unreachable) cur.add(new int[]{value, moves});
            }
            if (cur.isEmpty()) return -1;
            prev = cur;
        }
        int fewest = unreachable;
        for (int[] p : prev) fewest = Math.min(fewest, p[1]);
        return fewest;
    }
}
