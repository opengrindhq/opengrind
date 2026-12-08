import java.util.ArrayList;
import java.util.List;

/** Owns the buffer, the disk and the waiting callers, and keeps durable before acknowledged. */
class Journal {
    private final Disk disk = new Disk();
    private final AckQueue acks = new AckQueue();
    private final RecordCodec codec;
    private final List<String> pending = new ArrayList<>();
    private int durable = 0;
    private int batch = 0;
    private boolean down = false;

    Journal(RecordCodec codec) {
        this.codec = codec;
    }

    long append(String thread, String payload) {
        if (down || payload.isEmpty()) return -1;
        pending.add(payload);
        long seq = durable + pending.size();
        acks.waitFor(thread, seq);
        if (batch > 0 && pending.size() >= batch) sync();
        return seq;
    }

    int sync() {
        if (down || pending.isEmpty()) return 0;
        StringBuilder out = new StringBuilder();
        for (String payload : pending) {
            out.append(codec.encode(payload));
        }
        disk.write(out.toString());
        int count = pending.size();
        durable += count;
        pending.clear();
        acks.release(durable);
        return count;
    }

    int durableCount() {
        return durable;
    }

    List<String> readLog() {
        return new LogScan(codec, disk.read()).payloads;
    }

    void crash(int tornChars) {
        if (down) return;
        down = true;
        if (tornChars > 0 && !pending.isEmpty()) {
            String record = codec.encode(pending.get(0));
            disk.write(record.substring(0, Math.min(tornChars, record.length() - 1)));
        }
        pending.clear();
        acks.drop();
    }

    List<String> recover() {
        LogScan scan = new LogScan(codec, disk.read());
        disk.truncate(scan.end);
        pending.clear();
        acks.drop();
        durable = scan.payloads.size();
        down = false;
        return scan.payloads;
    }

    boolean damage(int index) {
        return disk.damage(index);
    }

    void setBatch(int size) {
        batch = size;
    }

    List<String> takeAcks() {
        return acks.take();
    }
}
