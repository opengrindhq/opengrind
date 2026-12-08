class Solution {
    public int guessMajority(ArrayReader reader) {
        int n = reader.length();
        int same = 1;
        int other = -1;
        for (int i = 1; i < n; i++) {
            // Three indices that are neither 0 nor i, so the two queries differ only in index 0 versus index i.
            int[] base = i <= 4 ? new int[] {1, 2, 3, 4} : new int[] {1, 2, 3};
            List<Integer> trio = new ArrayList<>();
            for (int j : base) {
                if (j != i) trio.add(j);
            }
            List<Integer> withRef = new ArrayList<>(trio);
            withRef.add(0);
            Collections.sort(withRef);
            List<Integer> withI = new ArrayList<>(trio);
            withI.add(i);
            Collections.sort(withI);
            int a = reader.query(withRef.get(0), withRef.get(1), withRef.get(2), withRef.get(3));
            int b = reader.query(withI.get(0), withI.get(1), withI.get(2), withI.get(3));
            if (a == b) {
                same++;
            } else if (other < 0) {
                other = i;
            }
        }
        if (2 * same > n) return 0;
        if (2 * (n - same) > n) return other;
        return -1;
    }
}
