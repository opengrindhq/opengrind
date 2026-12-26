class Solution {
    public long[] sumAtMost(int[] arr, int[] queries) {
        long[] out = new long[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int q = queries[j];
            long total = 0;
            for (int v : arr) {
                if (v <= q) {
                    total += v;
                }
            }
            out[j] = total;
        }
        return out;
    }
}
