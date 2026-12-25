class Solution {
    public int[] fairCandySwap(int[] aliceSizes, int[] bobSizes) {
        long aliceTotal = 0, bobTotal = 0;
        for (int size : aliceSizes) aliceTotal += size;
        for (int size : bobSizes) bobTotal += size;
        long gap = aliceTotal - bobTotal;
        long halfGap = gap / 2;
        Set<Long> bobSet = new HashSet<>();
        for (int size : bobSizes) bobSet.add((long) size);
        for (int a : aliceSizes) {
            long needed = a - halfGap;
            boolean inBob = bobSet.contains(needed);
            if (inBob) return new int[]{a, (int) needed};
        }
        return new int[0];
    }
}
