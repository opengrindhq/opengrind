class Solution {
    private final int unreachable = Integer.MAX_VALUE;
    private int fewest = unreachable;
    private int[] a;
    private int[] B;

    private boolean rises() {
        for (int i = 1; i < B.length; i++) {
            if (B[i - 1] >= B[i]) return false;
        }
        return true;
    }

    private void build(int i, int moves) {
        if (i == a.length) {
            boolean rising = rises();
            if (rising) fewest = Math.min(fewest, moves);
            return;
        }
        for (int[] option : new int[][]{{-a[i], 1}, {0, 0}, {a[i], 1}}) {
            int value = option[0], cost = option[1];
            B[i] = value;
            build(i + 1, moves + cost);
        }
    }

    public int minMoves(int[] a) {
        this.a = a;
        this.B = new int[a.length];
        build(0, 0);
        return fewest == unreachable ? -1 : fewest;
    }
}
