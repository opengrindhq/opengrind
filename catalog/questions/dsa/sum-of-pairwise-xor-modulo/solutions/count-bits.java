class Solution {
    public int sumPairwiseXorModulo(int[] arr1, int[] arr2) {
        final long MOD = 1000000007L;
        long n = arr1.length;
        long total = 0;
        for (int b = 0; b < 31; b++) {
            long ones1 = 0, ones2 = 0;
            for (int x : arr1) ones1 += (x >> b) & 1;
            for (int y : arr2) ones2 += (y >> b) & 1;
            long differing = ones1 * (n - ones2) + (n - ones1) * ones2;
            total = (total + differing % MOD * ((1L << b) % MOD)) % MOD;
        }
        return (int) total;
    }
}
