class Solution {
    public int[] sumSmallerEarlier(int[] resistance) {
        final long MOD = 1_000_000_007L;
        int[] values = resistance.clone();
        Arrays.sort(values);
        int m = 0;
        for (int i = 0; i < values.length; i++) {
            if (m == 0 || values[i] != values[m - 1]) {
                values[m++] = values[i];
            }
        }
        long[] tree = new long[m + 1];
        int[] result = new int[resistance.length];
        for (int k = 0; k < resistance.length; k++) {
            int x = resistance[k];
            int r = Arrays.binarySearch(values, 0, m, x) + 1;
            long total = 0;
            for (int i = r - 1; i > 0; i -= i & -i) total += tree[i];
            result[k] = (int) (total % MOD);
            for (int i = r; i <= m; i += i & -i) tree[i] = (tree[i] + x) % MOD;
        }
        return result;
    }
}
