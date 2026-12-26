class Solution {
    public long[] sumAtMost(int[] arr, int[] queries) {
        int[] values = arr.clone();
        Arrays.sort(values);
        long[] prefix = new long[values.length + 1];  // prefix[k] is the sum of the first k sorted values
        for (int i = 0; i < values.length; i++) {
            prefix[i + 1] = prefix[i] + values[i];
        }

        long[] out = new long[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int q = queries[j];
            // The first lo values are at most q. Every value from index hi on is greater.
            int lo = 0, hi = values.length;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (values[mid] <= q) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            out[j] = prefix[lo];
        }
        return out;
    }
}
