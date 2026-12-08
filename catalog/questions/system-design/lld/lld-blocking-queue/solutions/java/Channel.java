import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.Deque;
import java.util.List;

/** Holds the items and the two waiting lists, and keeps them consistent. */
class Channel {
    static final String OK = "OK";
    static final String WAITING = "WAITING";
    static final String TIMEOUT = "TIMEOUT";
    static final String CLOSED = "CLOSED";
    static final String BAD = "BAD";
    /** A timeout that means no deadline. */
    static final long FOREVER = Long.MAX_VALUE;

    private final int capacity;
    private final Deque<String> items = new ArrayDeque<>();
    private final WaitList producers = new WaitList();
    private final WaitList consumers = new WaitList();
    private final WakeLog log = new WakeLog();
    private boolean closed = false;
    private long nextSeq = 1;

    Channel(int capacity) {
        this.capacity = Math.max(1, capacity);
    }

    static boolean validItem(String item) {
        if (item.isEmpty()) {
            return false;
        }
        for (int i = 0; i < item.length(); i++) {
            char c = item.charAt(i);
            if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))) {
                return false;
            }
        }
        return true;
    }

    String put(String thread, String item, long now, long timeout) {
        if (thread.isEmpty() || !validItem(item) || isWaiting(thread)) {
            return BAD;
        }
        if (closed) {
            return CLOSED;
        }
        Waiter consumer = consumers.poll();
        if (consumer != null) {
            log.add(consumer.thread + " got " + item);
            return OK;
        }
        if (items.size() < capacity) {
            items.addLast(item);
            return OK;
        }
        if (timeout <= 0) {
            return TIMEOUT;
        }
        producers.add(new Waiter(thread, item, nextSeq++, deadline(now, timeout)));
        return WAITING;
    }

    String take(String thread, long now, long timeout) {
        if (thread.isEmpty() || isWaiting(thread)) {
            return BAD;
        }
        String item = items.pollFirst();
        if (item != null) {
            Waiter producer = producers.poll();
            if (producer != null) {
                items.addLast(producer.item);
                log.add(producer.thread + " stored");
            }
            return item;
        }
        if (closed) {
            return CLOSED;
        }
        if (timeout <= 0) {
            return TIMEOUT;
        }
        consumers.add(new Waiter(thread, null, nextSeq++, deadline(now, timeout)));
        return WAITING;
    }

    int size() {
        return items.size();
    }

    List<String> waitingThreads() {
        List<Waiter> everyone = new ArrayList<>(producers.all());
        everyone.addAll(consumers.all());
        return names(everyone);
    }

    List<String> woken() {
        return log.drain();
    }

    boolean consistent() {
        if (items.size() > capacity) {
            return false;
        }
        if (!consumers.isEmpty() && !items.isEmpty()) {
            return false;
        }
        if (!producers.isEmpty() && items.size() < capacity) {
            return false;
        }
        if (closed && !(producers.isEmpty() && consumers.isEmpty())) {
            return false;
        }
        return true;
    }

    List<String> expire(long now) {
        List<Waiter> gone = new ArrayList<>(producers.expire(now));
        gone.addAll(consumers.expire(now));
        return names(gone);
    }

    boolean interrupt(String thread) {
        Waiter removed = producers.remove(thread);
        if (removed == null) {
            removed = consumers.remove(thread);
        }
        return removed != null;
    }

    void close() {
        if (closed) {
            return;
        }
        closed = true;
        List<Waiter> everyone = new ArrayList<>(producers.drain());
        everyone.addAll(consumers.drain());
        for (Waiter waiter : inOrder(everyone)) {
            log.add(waiter.thread + (waiter.item != null ? " refused" : " closed"));
        }
    }

    boolean isClosed() {
        return closed;
    }

    private boolean isWaiting(String thread) {
        return producers.has(thread) || consumers.has(thread);
    }

    private static long deadline(long now, long timeout) {
        return timeout == FOREVER ? Waiter.NO_DEADLINE : now + timeout;
    }

    private static List<Waiter> inOrder(List<Waiter> waiters) {
        List<Waiter> ordered = new ArrayList<>(waiters);
        ordered.sort(Comparator.comparingLong((Waiter w) -> w.seq));
        return ordered;
    }

    private static List<String> names(List<Waiter> waiters) {
        List<String> names = new ArrayList<>();
        for (Waiter waiter : inOrder(waiters)) {
            names.add(waiter.thread);
        }
        return names;
    }
}
