class Solution {
    public long maxScore(int[] a, int[] b, int k) {
        int n = a.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(b[x], b[y]));
        PriorityQueue<Integer> heap = new PriorityQueue<>();
        long total = 0, best = 0;
        for (int i : order) {
            if (heap.size() == k - 1) best = Math.max(best, (total + a[i]) * (long) b[i]);
            heap.add(a[i]);
            total += a[i];
            if (heap.size() > k - 1) total -= heap.poll();
        }
        return best;
    }
}
