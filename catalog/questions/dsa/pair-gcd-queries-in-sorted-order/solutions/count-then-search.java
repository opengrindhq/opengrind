class Solution {
    public int[] gcdValues(int[] nums, long[] queries) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        long[] count = new long[top + 1];
        for (int x : nums) count[x]++;
        // exact[g]: how many pairs of positions have a gcd of exactly g
        long[] exact = new long[top + 1];
        for (int g = top; g >= 1; g--) {
            long together = 0; // how many numbers are g, 2g, 3g, ...
            for (int m = g; m <= top; m += g) together += count[m];
            long pairs = together * (together - 1) / 2;
            long larger = 0; // pairs already counted under 2g, 3g, ...
            for (int m = 2 * g; m <= top; m += g) larger += exact[m];
            exact[g] = pairs - larger;
        }
        // running[v]: how many pairs have a gcd of at most v
        long[] running = new long[top + 1];
        for (int v = 1; v <= top; v++) running[v] = running[v - 1] + exact[v];
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int found = firstAbove(running, queries[i]);
            answer[i] = found;
        }
        return answer;
    }

    // the first v with running[v] > q
    private int firstAbove(long[] running, long q) {
        int lo = 0, hi = running.length - 1;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (running[mid] > q) hi = mid; else lo = mid + 1;
        }
        return lo;
    }
}
