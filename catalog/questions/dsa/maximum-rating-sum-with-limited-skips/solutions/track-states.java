class Solution {
    public int maxRatingSum(int[] ratings) {
        long NEG = -1_000_000_000_000L;
        long taken = 0, skipped = NEG;
        for (int r : ratings) {
            long next = Math.max(taken, skipped) + r;
            skipped = taken;
            taken = next;
        }
        return (int) Math.max(taken, skipped);
    }
}
