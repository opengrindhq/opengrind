class Solution {
    public long connectSticks(int[] sticks) {
        List<Long> pile = new ArrayList<>();
        for (int s : sticks) pile.add((long) s);
        long total = 0;
        while (pile.size() > 1) {
            List<Long> ordered = new ArrayList<>(pile);
            Collections.sort(ordered);  // the whole pile again, shortest first
            long shorter = ordered.get(0);
            long longer = ordered.get(1);
            long joined = shorter + longer;
            total += joined;
            pile = new ArrayList<>(ordered.subList(2, ordered.size()));
            pile.add(joined);
        }
        return total;
    }
}
