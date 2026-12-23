class ZigzagIterator {
    private final List<Integer> items = new ArrayList<>();  // every value, in the order it comes out
    private int pos = 0;

    public ZigzagIterator(int[] v1, int[] v2) {
        int i = 0, j = 0;
        int turn = 0;
        while (i < v1.length || j < v2.length) {
            if ((turn == 0 && i < v1.length) || j >= v2.length) {
                items.add(v1[i]);
                i++;
            } else {
                items.add(v2[j]);
                j++;
            }
            turn = 1 - turn;
        }
    }

    public boolean hasNext() {
        return pos < items.size();
    }

    public int next() {
        int value = items.get(pos);
        pos++;
        return value;
    }
}
