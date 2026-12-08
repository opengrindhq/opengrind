/** One alert on one channel for one user, until it goes out or is given up. */
class Delivery {
    static final int MAX_ATTEMPTS = 3;
    static final long RETRY_AFTER = 10;

    final String alertId;
    final String user;
    final Channel channel;
    int attempts = 0;
    long due;

    Delivery(String alertId, String user, Channel channel, long due) {
        this.alertId = alertId;
        this.user = user;
        this.channel = channel;
        this.due = due;
    }

    boolean spent() {
        return attempts >= MAX_ATTEMPTS;
    }

    String line() {
        return channel.name + " " + alertId;
    }
}
