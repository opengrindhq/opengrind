class Solution {
    public int minHealth(int[] damage, int armor) {
        long best = sum(damage) + 1; // the start needed with no armor
        for (int spot = 0; spot < damage.length; spot++) {
            int hit = damage[spot];
            int saved = Math.min(armor, hit);
            int[] taken = damage.clone();
            taken[spot] = hit - saved;
            long lost = sum(taken);
            long needed = lost + 1;
            best = Math.min(best, needed);
        }
        return (int) best;
    }

    private long sum(int[] hits) {
        long total = 0;
        for (int hit : hits) {
            total += hit;
        }
        return total;
    }
}
