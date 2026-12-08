import java.util.List;

/** The class the tests call. It only passes calls along to the journal. */
class EventWriter {
    private final Journal journal = new Journal(new TextCodec());

    public EventWriter() {
    }

    public long append(String payload) {
        return journal.append("", payload);
    }

    public int sync() {
        return journal.sync();
    }

    public int durableCount() {
        return journal.durableCount();
    }

    public List<String> readLog() {
        return journal.readLog();
    }

    public void crash(int tornChars) {
        journal.crash(tornChars);
    }

    public List<String> recover() {
        return journal.recover();
    }

    public boolean damage(int index) {
        return journal.damage(index);
    }

    public long submit(String thread, String payload) {
        return journal.append(thread, payload);
    }

    public List<String> takeAcks() {
        return journal.takeAcks();
    }

    public void setBatch(int size) {
        journal.setBatch(size);
    }
}
