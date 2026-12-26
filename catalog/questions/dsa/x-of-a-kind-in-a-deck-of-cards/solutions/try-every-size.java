class Solution {
    public boolean hasGroupsSizeX(int[] deck) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int card : deck) {
            counts.merge(card, 1, Integer::sum);
        }
        for (int size = 2; size <= deck.length; size++) {
            boolean fits = true;
            for (int count : counts.values()) {
                int left = count % size;
                if (left > 0) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                return true;
            }
        }
        return false;
    }
}
