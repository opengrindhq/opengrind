class Solution {
    public long minPickupCost(int[] packages) {
        long n = packages.length;
        long fromFront = 0, units = 0;
        for (int i = 0; i < packages.length; i++) {
            fromFront += (long) (i + 2) * packages[i];
            units += packages[i];
        }
        return Math.min(fromFront, units * (n + 1));
    }
}
