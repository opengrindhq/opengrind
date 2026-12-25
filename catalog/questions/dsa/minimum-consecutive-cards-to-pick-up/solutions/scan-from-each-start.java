class Solution {
    public int minimumCardPickup(int[] cards) {
        int best = -1;
        int n = cards.length;
        for (int i = 0; i < n; i++) {
            // From each starting card, extend the run until it holds a matching pair.
            Set<Integer> seen = new HashSet<>();
            for (int j = i; j < n; j++) {
                if (seen.contains(cards[j])) {
                    int length = j - i + 1;
                    if (best == -1 || length < best) best = length;
                    break;
                }
                seen.add(cards[j]);
            }
        }
        return best;
    }
}
