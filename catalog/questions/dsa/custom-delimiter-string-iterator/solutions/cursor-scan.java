class SplitIterator {
    private final String text;
    private final char delimiter;
    private int pos = 0;
    private boolean finished = false;

    SplitIterator(String text, char delimiter) {
        this.text = text;
        this.delimiter = delimiter;
    }

    public boolean hasNext() {
        return !finished;
    }

    public String next() {
        int end = text.indexOf(delimiter, pos);
        if (end == -1) {
            finished = true;
            return text.substring(pos);
        }
        String piece = text.substring(pos, end);
        pos = end + 1;
        return piece;
    }
}
