import java.math.BigInteger;

class Solution {
    public int minSubsetDifference(int[] arr) {
        int n = arr.length;
        int total = 0;
        for (int x : arr) total += x;
        int best = total;
        // Up to 100 elements need up to 100 bits, more than a long has.
        BigInteger splits = BigInteger.ONE.shiftLeft(n);
        for (BigInteger mask = BigInteger.ZERO; mask.compareTo(splits) < 0; mask = mask.add(BigInteger.ONE)) {
            // Bit i of the mask says whether element i goes in this group.
            int group = 0;
            for (int i = 0; i < n; i++)
                if (mask.testBit(i)) group += arr[i];
            int other = total - group;
            int gap = Math.abs(other - group);
            best = Math.min(best, gap);
        }
        return best;
    }
}
