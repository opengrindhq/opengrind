class Solution {
    public int minSubsetForMaxOr(int[] arr) {
        int total = 0;
        for (int v : arr) total |= v;
        int size = 1;
        while (size <= total) size <<= 1;
        int inf = arr.length + 1;
        int[] best = new int[size];
        Arrays.fill(best, inf);
        best[0] = 0;
        Set<Integer> distinct = new HashSet<>();
        for (int v : arr) distinct.add(v);
        for (int v : distinct) {
            if (v == 0) continue;
            int[] prev = best.clone();
            for (int mask = 0; mask < size; mask++) {
                int nm = mask | v;
                best[nm] = Math.min(best[nm], prev[mask] + 1);
            }
        }
        return best[total];
    }
}
