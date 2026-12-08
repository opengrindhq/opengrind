class Solution {
    private final long[] prefix;
    private final long total;
    private final Random rng = new Random();

    public Solution(int[] w) {
        prefix = new long[w.length];
        long running = 0;
        for (int i = 0; i < w.length; i++) {
            running += w[i];
            prefix[i] = running;
        }
        total = running;
    }

    public int pickIndex() {
        // Every index owns as many numbers from 1 to the total as its weight, so a random number lands in its stretch.
        long r = 1 + Math.floorMod(rng.nextLong(), total);
        int low = 0, high = prefix.length - 1;
        while (low < high) {
            int mid = (low + high) / 2;
            if (prefix[mid] >= r) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }
}
