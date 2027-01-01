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
        int[] rads = new int[n], key = new int[n];
        for (int i = 0; i < n; i++) {
            rads[i] = radical(a[i]);
            if (!ids.containsKey(rads[i])) ids.put(rads[i], ids.size());
            key[i] = ids.get(rads[i]);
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
            while (cr < r) {
                cr++;
                int i = cr;
                int k = key[i];
                int same = cnt[k];
                cur += same;
                cnt[k] = same + 1;
            }
            while (cl > l) {
                cl--;
                int i = cl;
                int k = key[i];
                int same = cnt[k];
                cur += same;
                cnt[k] = same + 1;
            }
            while (cr > r) {
                int i = cr;
                int k = key[i];
                int same = cnt[k] - 1;
                cur -= same;
                cnt[k] = same;
                cr--;
            }
            while (cl < l) {
                int i = cl;
                int k = key[i];
                int same = cnt[k] - 1;
                cur -= same;
                cnt[k] = same;
                cl++;
            }
            ans[idx] = cur;
        }
        return ans;
    }
}
