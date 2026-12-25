class Solution {
    public int minimumCardPickup(int[] cards) {
        Map<Integer, Integer> lastAt = new HashMap<>();
        int best = -1;
        for (int j = 0; j < cards.length; j++) {
            int value = cards[j];
            Integer last = lastAt.get(value);  // the nearest earlier card with this value, if any
            if (last != null) {
                int length = j - last + 1;
                if (best == -1 || length < best) best = length;
            }
            lastAt.put(value, j);
        }
        return best;
    }
}
