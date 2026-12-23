class Solution {
    public int[] kMaxSumCombinations(int[] a, int[] b, int k) {
        Arrays.sort(a);
        Arrays.sort(b);
        int n = a.length;
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> Integer.compare(y[0], x[0]));
        // Start every row at its largest partner, then walk each row down one step at a time.
        int[] heads = new int[n];
        for (int i = 0; i < n; i++) heads[i] = a[i] + b[n - 1];
        for (int i = 0; i < n; i++) heap.add(new int[] {heads[i], i, n - 1});
        int[] out = new int[k];
        for (int t = 0; t < k; t++) {
            int[] top = heap.poll();
            int best = top[0], i = top[1], j = top[2];
            out[t] = best;
            if (j > 0) {
                int partner = b[j - 1];
                int lower = a[i] + partner;
                heap.add(new int[] {lower, i, j - 1});
            }
        }
        return out;
    }
}
