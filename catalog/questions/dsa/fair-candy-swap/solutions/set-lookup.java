class Solution {
    public int[] fairCandySwap(int[] aliceSizes, int[] bobSizes) {
        long sumA = 0, sumB = 0;
        for (int x : aliceSizes) sumA += x;
        for (int y : bobSizes) sumB += y;
        long halfGap = (sumA - sumB) / 2;
        Set<Long> bobSet = new HashSet<>();
        for (int y : bobSizes) bobSet.add((long) y);
        for (int a : aliceSizes) {
            long b = a - halfGap;
            if (bobSet.contains(b)) return new int[]{a, (int) b};
        }
        return new int[0];
    }
}
