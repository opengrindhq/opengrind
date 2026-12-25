class Solution {
    public int smallestRepunitDivByK(int k) {
        java.math.BigInteger divisor = java.math.BigInteger.valueOf(k);
        java.math.BigInteger n = java.math.BigInteger.ZERO;
        for (int length = 1; length <= k; length++) {
            n = n.multiply(java.math.BigInteger.TEN).add(java.math.BigInteger.ONE);
            int rest = n.mod(divisor).intValue();
            if (rest == 0) return length;
        }
        return -1;
    }
}
