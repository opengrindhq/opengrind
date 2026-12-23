class Solution {
    private final int[] w;
    private final long total;
    private final Random rng = new Random();

    public Solution(int[] w) {
        this.w = w;
        long sum = 0;
        for (int x : w) sum += x;
        total = sum;
    }

    public int pickIndex() {
        long r = 1 + Math.floorMod(rng.nextLong(), total);
        long left = r; // how far into the remaining weights the number still has to go
        for (int i = 0; i < w.length; i++) {
            int x = w[i];
            if (left <= x) return i;
            left -= x;
        }
        return -1; // never reached: r is at most the total
    }
}
