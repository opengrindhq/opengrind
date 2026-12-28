class Solution {
    public int[] sumSmallerEarlier(int[] resistance) {
        final long MOD = 1_000_000_007L;
        int[] values = resistance.clone();
        Arrays.sort(values);
        int size = 0;
        for (int k = 0; k < values.length; k++) {
            if (size == 0 || values[k] != values[size - 1]) {
                values[size++] = values[k];
            }
        }
        long[] tree = new long[size + 1];  // tree[i]: the sum stored in block i; block 0 is not used
        int[] result = new int[resistance.length];
        for (int k = 0; k < resistance.length; k++) {
            int x = resistance[k];
            int rank = Arrays.binarySearch(values, 0, size, x) + 1;
            long total = 0;
            for (int i = rank - 1; i > 0; i -= i & -i) total += tree[i];
            result[k] = (int) (total % MOD);
            for (int i = rank; i <= size; i += i & -i) tree[i] = (tree[i] + x) % MOD;
        }
        return result;
    }
}
