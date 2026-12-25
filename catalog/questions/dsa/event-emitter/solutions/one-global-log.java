class EventEmitter {
    private record Entry(String event, int id, boolean isOnce) {}

    // Every listener of every event, in the order added.
    private List<Entry> log = new ArrayList<>();

    public EventEmitter() {}

    public void subscribe(String event, int listenerId) {
        log.add(new Entry(event, listenerId, false));
    }

    public void once(String event, int listenerId) {
        log.add(new Entry(event, listenerId, true));
    }

    public boolean off(String event, int listenerId) {
        for (int i = 0; i < log.size(); i++) {
            Entry entry = log.get(i);
            if (entry.event().equals(event) && entry.id() == listenerId) {
                log.remove(i);
                return true;
            }
        }
        return false;
    }

    public List<Integer> emit(String event) {
        List<Integer> ran = new ArrayList<>();
        for (Entry entry : log) {
            if (entry.event().equals(event)) ran.add(entry.id());
        }
        if (!ran.isEmpty()) {
            List<Entry> kept = new ArrayList<>();
            for (Entry entry : log) {
                if (!(entry.event().equals(event) && entry.isOnce())) kept.add(entry);
            }
            log = kept;
        }
        return ran;
    }

    public int listenerCount(String event) {
        int count = 0;
        for (Entry entry : log) {
            if (entry.event().equals(event)) count++;
        }
        return count;
    }
}
