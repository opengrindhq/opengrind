class DataStream {
    private final int value;
    private final int k;
    private final List<Integer> stream = new ArrayList<>();

    public DataStream(int value, int k) {
        this.value = value;
        this.k = k;
    }

    public boolean consec(int num) {
        stream.add(num);
        int start = stream.size() - k;  // where the last k numbers begin
        if (start < 0) return false;
        for (int i = start; i < stream.size(); i++) {
            if (stream.get(i) != value) return false;
        }
        return true;
    }
}
