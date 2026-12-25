class Solution {
    public int[] fairCandySwap(int[] aliceSizes, int[] bobSizes) {
        long aliceTotal = 0, bobTotal = 0;
        for (int size : aliceSizes) aliceTotal += size;
        for (int size : bobSizes) bobTotal += size;
        long gap = aliceTotal - bobTotal;
        for (int a : aliceSizes) {
            for (int b : bobSizes) {
                // Alice loses a - b and Bob gains it, so the gap closes by twice that.
                long moved = a - b;
                long closes = 2 * moved;
                if (closes == gap) return new int[]{a, b};
            }
        }
        return new int[0];
    }
}
