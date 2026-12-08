class Solution {
    public boolean hasGroupsSizeX(int[] deck) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int card : deck) {
            counts.merge(card, 1, Integer::sum);
        }
        // Fold the counts into their greatest common divisor, the biggest size that divides them all.
        int g = 0;
        for (int c : counts.values()) {
            int a = g, b = c;
            while (b != 0) {
                int t = a % b;
                a = b;
                b = t;
            }
            g = a;
        }
        return g >= 2;
    }
}
