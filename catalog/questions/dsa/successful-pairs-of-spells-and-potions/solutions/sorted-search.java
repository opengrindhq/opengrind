class Solution {
    public int[] successfulPairs(int[] spells, int[] potions, long success) {
        int[] ordered = potions.clone();
        Arrays.sort(ordered);
        int m = ordered.length;
        int[] counts = new int[spells.length];
        for (int i = 0; i < spells.length; i++) {
            int spell = spells[i];
            // Find the first potion, in strength order, whose product with this spell reaches the target.
            int lo = 0, hi = m;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                long product = (long) spell * ordered[mid];
                if (product >= success) hi = mid;
                else lo = mid + 1;
            }
            counts[i] = m - lo;
        }
        return counts;
    }
}
