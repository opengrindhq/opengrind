class Solution {
    public int minSmoke(int[] colors) {
        int least = smoke(colors, 0, colors.length - 1);
        return least;
    }

    // Least smoke to merge potions i through j into one.
    private int smoke(int[] colors, int i, int j) {
        if (i == j) return 0;
        int cheapest = Integer.MAX_VALUE;
        for (int k = i; k < j; k++) {
            // The last merge comes after potion k. Each side is one potion by then.
            int before = smoke(colors, i, k);
            int after = smoke(colors, k + 1, j);
            int left = sum(colors, i, k) % 100;
            int right = sum(colors, k + 1, j) % 100;
            int merge = left * right;
            int total = before + after + merge;
            cheapest = Math.min(cheapest, total);
        }
        return cheapest;
    }

    private int sum(int[] colors, int from, int to) {
        int s = 0;
        for (int p = from; p <= to; p++) s += colors[p];
        return s;
    }
}
