class Solution {
    public int maxConnections(int[] a, int[] b) {
        int n = a.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> Integer.compare(a[x], a[y]));
        int[] tails = new int[n];
        int size = 0;
        for (int idx : order) {
            int v = b[idx];
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (tails[mid] < v) lo = mid + 1;
                else hi = mid;
            }
            tails[lo] = v;
            if (lo == size) size++;
        }
        return size;
    }
}
