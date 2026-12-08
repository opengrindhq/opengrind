class Solution {
    public int maxTotalReward(int[] rewardValues) {
        int[] values = Arrays.stream(rewardValues).distinct().sorted().toArray();
        // Bit s is set when a total of s can be reached.
        java.math.BigInteger reach = java.math.BigInteger.ONE;
        for (int v : values) {
            // Only totals below v can take v.
            java.math.BigInteger below = java.math.BigInteger.ONE.shiftLeft(v).subtract(java.math.BigInteger.ONE);
            reach = reach.or(reach.and(below).shiftLeft(v));
        }
        return reach.bitLength() - 1;
    }
}
