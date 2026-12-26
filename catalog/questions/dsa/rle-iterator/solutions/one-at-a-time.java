class RLEIterator {
    private final int[][] pairs;  // each entry is {elements not used up yet, value}
    private int current;

    public RLEIterator(int[] encoding) {
        pairs = new int[encoding.length / 2][];
        for (int i = 0; i < encoding.length; i += 2) {
            pairs[i / 2] = new int[] {encoding[i], encoding[i + 1]};
        }
        current = 0;
    }

    public int next(int n) {
        int want = n;
        int last = -1;
        while (want > 0 && current < pairs.length) {
            int[] pair = pairs[current];
            if (pair[0] == 0) {
                current += 1;
                continue;
            }
            pair[0] -= 1;
            last = pair[1];
            want -= 1;
        }
        return want == 0 ? last : -1;
    }
}
