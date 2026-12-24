class Solution {
    public int[] successfulPairs(int[] spells, int[] potions, long success) {
        int[] counts = new int[spells.length];
        for (int i = 0; i < spells.length; i++) {
            int spell = spells[i];
            int total = 0;
            for (int potion : potions) {
                // The product can reach 10^10, which needs 64 bits.
                long product = (long) spell * potion;
                if (product >= success) total++;
            }
            counts[i] = total;
        }
        return counts;
    }
}
