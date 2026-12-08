import java.util.List;

/** The class the tests call. It only passes calls along to the channel. */
class BoundedQueue {
    private final Channel channel;

    public BoundedQueue(int capacity) {
        channel = new Channel(capacity);
    }

    public String put(String thread, String item) {
        return channel.put(thread, item, 0, Channel.FOREVER);
    }

    public String take(String thread) {
        return channel.take(thread, 0, Channel.FOREVER);
    }

    public int size() {
        return channel.size();
    }

    public List<String> waitingThreads() {
        return channel.waitingThreads();
    }

    public List<String> woken() {
        return channel.woken();
    }

    public boolean consistent() {
        return channel.consistent();
    }

    public String putTimed(String thread, String item, long now, long timeout) {
        return channel.put(thread, item, now, timeout);
    }

    public String takeTimed(String thread, long now, long timeout) {
        return channel.take(thread, now, timeout);
    }

    public List<String> advance(long now) {
        return channel.expire(now);
    }

    public boolean interrupt(String thread) {
        return channel.interrupt(thread);
    }

    public void close() {
        channel.close();
    }

    public boolean isClosed() {
        return channel.isClosed();
    }
}
