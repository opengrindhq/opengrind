class OrderedStream {
    private final int n;
    private int nextId = 1;
    private final String[] slots;  // slots[id] holds that id's value once it arrives
    private final boolean[] filled;

    public OrderedStream(int n) {
        this.n = n;
        this.slots = new String[n + 1];
        this.filled = new boolean[n + 1];
    }

    public List<String> insert(int idKey, String value) {
        slots[idKey] = value;
        filled[idKey] = true;
        List<String> chunk = new ArrayList<>();
        while (nextId <= n && filled[nextId]) {
            chunk.add(slots[nextId]);
            nextId++;
        }
        return chunk;
    }
}
