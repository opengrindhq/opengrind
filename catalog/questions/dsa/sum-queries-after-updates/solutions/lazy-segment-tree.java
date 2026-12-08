class Solution {
    private int[] ones;
    private boolean[] flip;

    public long[] handleQuery(int[] nums1, int[] nums2, int[][] queries) {
        int n = nums1.length;
        ones = new int[4 * n];
        flip = new boolean[4 * n];
        build(1, 0, n - 1, nums1);
        long total = 0;
        for (int x : nums2) total += x;
        List<Long> answers = new ArrayList<>();
        for (int[] q : queries) {
            if (q[0] == 1) {
                update(1, 0, n - 1, q[1], q[2]);
            } else if (q[0] == 2) {
                total += (long) q[1] * ones[1];
            } else {
                answers.add(total);
            }
        }
        long[] result = new long[answers.size()];
        for (int i = 0; i < result.length; i++) result[i] = answers.get(i);
        return result;
    }

    private void build(int node, int lo, int hi, int[] bits) {
        if (lo == hi) {
            ones[node] = bits[lo];
            return;
        }
        int mid = (lo + hi) / 2;
        build(2 * node, lo, mid, bits);
        build(2 * node + 1, mid + 1, hi, bits);
        ones[node] = ones[2 * node] + ones[2 * node + 1];
    }

    private void apply(int node, int lo, int hi) {
        ones[node] = hi - lo + 1 - ones[node];
        flip[node] = !flip[node];
    }

    private void update(int node, int lo, int hi, int left, int right) {
        if (right < lo || hi < left) return;
        if (left <= lo && hi <= right) {
            apply(node, lo, hi);
            return;
        }
        int mid = (lo + hi) / 2;
        if (flip[node]) {
            apply(2 * node, lo, mid);
            apply(2 * node + 1, mid + 1, hi);
            flip[node] = false;
        }
        update(2 * node, lo, mid, left, right);
        update(2 * node + 1, mid + 1, hi, left, right);
        ones[node] = ones[2 * node] + ones[2 * node + 1];
    }
}
