import java.util.List;

/** The class the tests call. It only passes calls along. */
class Notifier {
    private final Channels channels = new Channels();
    private final Recipients recipients = new Recipients();
    private final Dispatcher dispatcher = new Dispatcher(recipients, channels);

    public Notifier() {
    }

    public boolean addUser(String user) {
        return recipients.add(user);
    }

    public boolean setChannel(String user, String channel, boolean on) {
        return recipients.setChannel(user, channels.get(channel), on);
    }

    public int send(String alertId, String user, long at) {
        return dispatcher.submit(alertId, user, at);
    }

    public List<String> outbox(String user) {
        return dispatcher.outbox(user);
    }

    public boolean setQuiet(String user, int start, int end) {
        return recipients.setQuiet(user, start, end);
    }

    public int flush(long at) {
        return dispatcher.flush(at);
    }

    public int pending(String user) {
        return dispatcher.pending(user);
    }

    public void failNext(String channel, int count) {
        channels.failNext(channel, count);
    }

    public List<String> failed(String user) {
        return dispatcher.failed(user);
    }

    public boolean addChannel(String channel, boolean interrupts) {
        return channels.add(channel, interrupts);
    }
}
