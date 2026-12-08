class Solution {
    public long countEvenXorTriplets(int[] a, int[] b, int[] c) {
        long[] pa = parityCounts(a);
        long[] pb = parityCounts(b);
        long[] pc = parityCounts(c);
        long total = 0;
        for (int x = 0; x < 2; x++)
            for (int y = 0; y < 2; y++)
                for (int z = 0; z < 2; z++)
                    if ((x + y + z) % 2 == 0) total += pa[x] * pb[y] * pc[z];
        return total;
    }

    private long[] parityCounts(int[] values) {
        long[] counts = new long[2];
        for (int v : values) counts[Integer.bitCount(v) % 2]++;
        return counts;
    }
}
