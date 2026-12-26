class RLEIterator {
    private final int[] encoding;
    private int pair;     // index of the current pair; always even
    private long left;    // elements of that pair not used up yet

    public RLEIterator(int[] encoding) {
        this.encoding = encoding;
        this.pair = 0;
        this.left = encoding[0];
    }

    public int next(int n) {
        long want = n;
        while (pair < encoding.length && left < want) {
            want -= left;
            pair += 2;
            left = pair < encoding.length ? encoding[pair] : 0;
        }
        int answer;
        if (pair >= encoding.length) {
            answer = -1;
        } else {
            left -= want;
            answer = encoding[pair + 1];
        }
        return answer;
    }
}
