class Solution {
    public int[] distinctInRanges(int[] nums, int[][] ops) {
        int[] updPos = new int[ops.length];
        int[] updVal = new int[ops.length];
        int u = 0;
        List<int[]> qs = new ArrayList<>();
        for (int[] op : ops) {
            if (op[0] == 1) {
                qs.add(new int[]{op[1] - 1, op[2] - 1, u, qs.size()});
            } else {
                updPos[u] = op[1] - 1;
                updVal[u] = op[2];
                u++;
            }
        }
        int[] arr = nums.clone();
        int block = Math.max(1, (int) Math.round(Math.pow(nums.length, 2.0 / 3.0)));
        qs.sort((a, b) -> {
            if (a[0] / block != b[0] / block) return Integer.compare(a[0] / block, b[0] / block);
            if (a[1] / block != b[1] / block) return Integer.compare(a[1] / block, b[1] / block);
            return Integer.compare(a[2], b[2]);
        });
        int[] freq = new int[1000001];
        int distinct = 0;
        int cl = 0, cr = -1, ct = 0;
        int[] answers = new int[qs.size()];
        for (int[] q : qs) {
            int l = q[0], r = q[1], t = q[2], idx = q[3];
            while (ct != t) {
                boolean forward = ct < t;
                int k = forward ? ct : ct - 1;
                int p = updPos[k];
                int v = updVal[k];
                if (cl <= p && p <= cr) {
                    if (--freq[arr[p]] == 0) distinct--;
                    if (freq[v]++ == 0) distinct++;
                }
                int old = arr[p];
                arr[p] = v;
                updVal[k] = old;
                ct = forward ? k + 1 : k;
            }
            while (cr < r) {
                cr++;
                if (freq[arr[cr]]++ == 0) distinct++;
            }
            while (cl > l) {
                cl--;
                if (freq[arr[cl]]++ == 0) distinct++;
            }
            while (cr > r) {
                if (--freq[arr[cr]] == 0) distinct--;
                cr--;
            }
            while (cl < l) {
                if (--freq[arr[cl]] == 0) distinct--;
                cl++;
            }
            answers[idx] = distinct;
        }
        return answers;
    }
}
