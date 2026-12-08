class Solution {
    public int sumCounts(int[] nums) {
        final long MOD = 1000000007L;
        int n = nums.length;
        int size = 1;
        while (size < n) size *= 2;
        long[] length = new long[2 * size];
        Arrays.fill(length, 1);
        for (int v = size - 1; v >= 1; v--) length[v] = 2 * length[2 * v];
        long[] add = new long[2 * size];
        long[] s1 = new long[2 * size];
        long[] s2 = new long[2 * size];
        Map<Integer, Integer> last = new HashMap<>();
        long total = 0;
        for (int r = 0; r < n; r++) {
            int start = last.getOrDefault(nums[r], -1) + 1;
            last.put(nums[r], r);
            int lo = start + size, hi = r + size + 1;
            int leftLeaf = lo, rightLeaf = hi - 1;
            while (lo < hi) {
                if ((lo & 1) == 1) {
                    s2[lo] += 2 * s1[lo] + length[lo];
                    s1[lo] += length[lo];
                    add[lo]++;
                    lo++;
                }
                if ((hi & 1) == 1) {
                    hi--;
                    s2[hi] += 2 * s1[hi] + length[hi];
                    s1[hi] += length[hi];
                    add[hi]++;
                }
                lo >>= 1;
                hi >>= 1;
            }
            int v = leftLeaf >> 1, w = rightLeaf >> 1;
            while (v > 0) {
                pull(v, add, length, s1, s2);
                if (w != v) pull(w, add, length, s1, s2);
                v >>= 1;
                w >>= 1;
            }
            total = (total + s2[1]) % MOD;
        }
        return (int) total;
    }

    private static void pull(int node, long[] add, long[] length, long[] s1, long[] s2) {
        long a = add[node], c = s1[2 * node] + s1[2 * node + 1];
        s1[node] = a * length[node] + c;
        s2[node] = a * a * length[node] + 2 * a * c + s2[2 * node] + s2[2 * node + 1];
    }
}
