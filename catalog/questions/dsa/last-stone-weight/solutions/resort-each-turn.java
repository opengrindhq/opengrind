class Solution {
    public int lastStoneWeight(int[] stones) {
        List<Integer> pile = new ArrayList<>();
        for (int s : stones) {
            pile.add(s);
        }
        while (pile.size() > 1) {
            List<Integer> ordered = new ArrayList<>(pile);
            ordered.sort(Collections.reverseOrder());  // the whole pile again, heaviest first
            int heavier = ordered.get(0);
            int lighter = ordered.get(1);
            int leftover = heavier - lighter;
            pile = new ArrayList<>(ordered.subList(2, ordered.size()));
            if (leftover > 0) {
                pile.add(leftover);
            }
        }
        return pile.isEmpty() ? 0 : pile.get(0);
    }
}
