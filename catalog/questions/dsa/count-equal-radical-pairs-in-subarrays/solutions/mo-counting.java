class Solution {
    private static int radical(int x) {
        int r = 1;
        for (int p = 2; p * p <= x; p++) {
            if (x % p == 0) {
                r *= p;
                while (x % p == 0) x /= p;
            }
        }
        return x > 1 ? r * x : r;
    }

    public long[] countPairs(int[] a, int[] left, int[] right) {
        int n = a.length, q = left.length;
        Map<Integer, Integer> ids = new HashMap<>();
        int[] key = new int[n];
        for (int i = 0; i < n; i++) {
            int r = radical(a[i]);
            if (!ids.containsKey(r)) ids.put(r, ids.size());
            key[i] = ids.get(r);
        }
        int block = Math.max(1, (int) Math.sqrt(n));
        Integer[] order = new Integer[q];
        for (int i = 0; i < q; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> {
            int bx = left[x] / block, by = left[y] / block;
            if (bx != by) return Integer.compare(bx, by);
            return bx % 2 == 0 ? Integer.compare(right[x], right[y]) : Integer.compare(right[y], right[x]);
        });
        int[] cnt = new int[ids.size()];
        long[] ans = new long[q];
        long cur = 0;
        int cl = 0, cr = -1;
        for (int idx : order) {
            int l = left[idx], r = right[idx];
            while (cr < r) { cr++; cur += cnt[key[cr]]; cnt[key[cr]]++; }
            while (cl > l) { cl--; cur += cnt[key[cl]]; cnt[key[cl]]++; }
            while (cr > r) { cnt[key[cr]]--; cur -= cnt[key[cr]]; cr--; }
            while (cl < l) { cnt[key[cl]]--; cur -= cnt[key[cl]]; cl++; }
            ans[idx] = cur;
        }
        return ans;
    }
}
