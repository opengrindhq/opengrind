class Solution {
    public int sumPairwiseXorModulo(int[] arr1, int[] arr2) {
        final long MOD = 1000000007L;
        long total = 0;
        for (int x : arr1) {
            for (int y : arr2) {
                int xored = x ^ y; // a 1 in every place where the two numbers differ
                // The full sum can pass 64 bits, so keep only the remainder.
                total = (total + xored) % MOD;
            }
        }
        return (int) total;
    }
}
