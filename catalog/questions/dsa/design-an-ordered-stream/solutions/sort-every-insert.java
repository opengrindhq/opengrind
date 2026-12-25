class OrderedStream {
    private final int n;
    private final Map<Integer, String> stored = new HashMap<>();
    private int returned = 0;  // ids 1 through returned have already gone out

    public OrderedStream(int n) {
        this.n = n;
    }

    public List<String> insert(int idKey, String value) {
        stored.put(idKey, value);
        List<String> ready = new ArrayList<>();
        int nextId = returned + 1;
        // Sort every stored pair again on each insert, then walk the ids from the front.
        List<Map.Entry<Integer, String>> inOrder = new ArrayList<>(stored.entrySet());
        inOrder.sort(Map.Entry.comparingByKey());
        for (Map.Entry<Integer, String> pair : inOrder) {
            int key = pair.getKey();
            if (key == nextId) {
                ready.add(pair.getValue());
                nextId++;
            } else if (key > nextId) {
                break;
            }
        }
        returned = nextId - 1;
        return ready;
    }
}
