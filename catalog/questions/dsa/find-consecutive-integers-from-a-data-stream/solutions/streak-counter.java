class DataStream {
    private final int value;
    private final int k;
    // How many numbers in a row, ending with the newest, equal value.
    private int run = 0;

    public DataStream(int value, int k) {
        this.value = value;
        this.k = k;
    }

    public boolean consec(int num) {
        run = num == value ? run + 1 : 0;
        return run >= k;
    }
}
