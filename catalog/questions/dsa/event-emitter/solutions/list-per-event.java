class EventEmitter {
    // For each event, its listeners in the order added: {id, 1 if once else 0}.
    private final Map<String, List<int[]>> listeners = new HashMap<>();

    public EventEmitter() {}

    public void subscribe(String event, int listenerId) {
        listeners.computeIfAbsent(event, e -> new ArrayList<>()).add(new int[]{listenerId, 0});
    }

    public void once(String event, int listenerId) {
        listeners.computeIfAbsent(event, e -> new ArrayList<>()).add(new int[]{listenerId, 1});
    }

    public boolean off(String event, int listenerId) {
        List<int[]> list = listeners.get(event);
        if (list == null) return false;
        for (int i = 0; i < list.size(); i++) {
            if (list.get(i)[0] == listenerId) {
                list.remove(i);
                return true;
            }
        }
        return false;
    }

    public List<Integer> emit(String event) {
        List<Integer> ran = new ArrayList<>();
        List<int[]> list = listeners.get(event);
        if (list == null) return ran;
        List<int[]> kept = new ArrayList<>();
        for (int[] entry : list) {
            ran.add(entry[0]);
            if (entry[1] == 0) kept.add(entry);
        }
        listeners.put(event, kept);
        return ran;
    }

    public int listenerCount(String event) {
        List<int[]> list = listeners.get(event);
        return list == null ? 0 : list.size();
    }
}
