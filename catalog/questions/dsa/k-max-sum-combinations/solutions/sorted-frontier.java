class Solution {
    public int[] kMaxSumCombinations(int[] a, int[] b, int k) {
        Arrays.sort(a);
        Arrays.sort(b);
        int n = a.length;
        PriorityQueue<int[]> pq = new PriorityQueue<>((x, y) -> Integer.compare(y[0], x[0]));
        for (int i = 0; i < n; i++) pq.add(new int[] {a[i] + b[n - 1], i, n - 1});
        int[] out = new int[k];
        for (int t = 0; t < k; t++) {
            int[] top = pq.poll();
            out[t] = top[0];
            int i = top[1], j = top[2];
            if (j > 0) pq.add(new int[] {a[i] + b[j - 1], i, j - 1});
        }
        return out;
    }
}
