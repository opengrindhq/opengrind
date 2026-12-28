class Solution {
    public int minSubsetForMaxOr(int[] arr) {
        // OR-ing in one more number never removes a bit, so the largest OR takes every number.
        int total = 0;
        for (int x : arr) total |= x;
        int size = 1;
        while (size <= total) size <<= 1;
        int inf = arr.length + 1; // more numbers than there are
        // best[mask] is the fewest numbers whose OR is exactly mask.
        int[] best = new int[size];
        Arrays.fill(best, inf);
        best[0] = 0;
        Set<Integer> distinct = new HashSet<>();
        for (int x : arr) distinct.add(x);
        for (int v : distinct) {
            if (v == 0) continue;
            int[] prev = best.clone();
            for (int mask = 0; mask < size; mask++) {
                int joined = mask | v;
                best[joined] = Math.min(best[joined], prev[mask] + 1);
            }
        }
        return best[total];
    }
}
