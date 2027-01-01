class Solution {
    public long countEvenXorTriplets(int[] a, int[] b, int[] c) {
        long total = 0;
        for (int x : a)
            for (int y : b)
                for (int z : c) {
                    int xor = x ^ y ^ z;
                    int ones = Integer.bitCount(xor);
                    if (ones % 2 == 0) total++;
                }
        return total;
    }
}
