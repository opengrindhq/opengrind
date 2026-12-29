class Solution {
    public int maxDepth(int[] arr) {
        int n = arr.length;
        int[] prv = new int[n + 2], nxt = new int[n + 2];
        int[] before = new int[n + 2], after = new int[n + 2], depth = new int[n + 2];
        for (int v = 0; v <= n + 1; v++) {
            prv[v] = v - 1;
            nxt[v] = v + 1;
        }
        for (int i = n - 1; i >= 0; i--) {
            int last = arr[i];
            int lo = prv[last], hi = nxt[last];
            before[last] = lo;
            after[last] = hi;
            nxt[lo] = hi;
            prv[hi] = lo;
        }
        int best = 0;
        for (int i = 0; i < n; i++) {
            int x = arr[i];
            int small = before[x], large = after[x];
            depth[x] = 1 + Math.max(depth[small], depth[large]);
            best = Math.max(best, depth[x]);
        }
        return best;
    }
}
