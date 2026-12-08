class Solution {
    public int minimumCardPickup(int[] cards) {
        // Values are at most 10^6, so a direct table of last positions is enough.
        int[] lastSeen = new int[1000001];
        Arrays.fill(lastSeen, -1);
        int best = -1;
        for (int j = 0; j < cards.length; j++) {
            int value = cards[j];
            if (lastSeen[value] != -1) {
                int run = j - lastSeen[value] + 1;
                if (best == -1 || run < best) best = run;
            }
            lastSeen[value] = j;
        }
        return best;
    }
}
