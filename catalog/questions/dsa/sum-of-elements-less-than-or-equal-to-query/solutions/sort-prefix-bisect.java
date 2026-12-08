class Solution {
    public long[] sumAtMost(int[] arr, int[] queries) {
        int[] values = arr.clone();
        Arrays.sort(values);
        long[] prefix = new long[values.length + 1];
        for (int i = 0; i < values.length; i++) {
            prefix[i + 1] = prefix[i] + values[i];
        }
        long[] out = new long[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int lo = 0, hi = values.length;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (values[mid] <= queries[j]) {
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
