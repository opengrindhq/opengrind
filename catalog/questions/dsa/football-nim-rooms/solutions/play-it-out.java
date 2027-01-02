class Solution {
    public boolean canFirstPlayerWin(int[] room1, int[] room2) {
        return firstOutlasts(room1, room2) || firstOutlasts(room2, room1);
    }

    private boolean firstOutlasts(int[] firstRoom, int[] secondRoom) {
        List<Integer> firstLeft = new ArrayList<>();
        List<Integer> secondLeft = new ArrayList<>();
        for (int size : firstRoom) firstLeft.add(size);
        for (int size : secondRoom) secondLeft.add(size);
        while (takeOne(firstLeft)) {
            if (!takeOne(secondLeft)) return true; // the second player can't move
        }
        return false; // the first player can't move
    }

    private boolean takeOne(List<Integer> baskets) {
        while (!baskets.isEmpty() && baskets.get(baskets.size() - 1) <= 0) {
            baskets.remove(baskets.size() - 1); // this basket is empty
        }
        if (baskets.isEmpty()) return false;
        int last = baskets.size() - 1;
        baskets.set(last, baskets.get(last) - 1);
        return true;
    }
}
