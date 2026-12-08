class Solution {
    public boolean isNStraightHand(int[] hand, int groupSize) {
        if (hand.length % groupSize != 0) {
            return false;
        }
        TreeMap<Integer, Integer> counts = new TreeMap<>();
        for (int card : hand) {
            counts.merge(card, 1, Integer::sum);
        }
        for (int start : new ArrayList<>(counts.keySet())) {
            int groupsHere = counts.get(start);
            if (groupsHere == 0) {
                continue;
            }
            for (int value = start; value < start + groupSize; value++) {
                int left = counts.getOrDefault(value, 0);
                if (left < groupsHere) {
                    return false;
                }
                counts.put(value, left - groupsHere);
            }
        }
        return true;
    }
}
