import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** Turns an alert into deliveries, and keeps the ones that must wait. */
class Dispatcher {
    private final Recipients recipients;
    private final Channels channels;
    private final Set<String> seen = new HashSet<>();
    private List<Delivery> waiting = new ArrayList<>();
    private final Map<String, List<String>> outboxes = new HashMap<>();
    private final Map<String, List<String>> givenUp = new HashMap<>();

    Dispatcher(Recipients recipients, Channels channels) {
        this.recipients = recipients;
        this.channels = channels;
    }

    int submit(String alertId, String user, long at) {
        Preferences preferences = recipients.get(user);
        if (alertId.isEmpty() || preferences == null || !seen.add(alertId)) {
            return 0;
        }
        int sent = 0;
        for (Channel channel : channels.inOrder) {
            if (!preferences.wants(channel)) {
                continue;
            }
            Delivery delivery = new Delivery(alertId, user, channel, at);
            if (deliver(delivery, at)) {
                sent++;
            } else if (!delivery.spent()) {
                waiting.add(delivery);
            }
        }
        return sent;
    }

    int flush(long at) {
        int sent = 0;
        List<Delivery> still = new ArrayList<>();
        for (Delivery delivery : waiting) {
            if (delivery.due <= at && deliver(delivery, at)) {
                sent++;
            } else if (!delivery.spent()) {
                still.add(delivery);
            }
        }
        waiting = still;
        return sent;
    }

    /** One try. True if it went out; a held delivery uses no attempt. */
    boolean deliver(Delivery delivery, long at) {
        if (recipients.get(delivery.user).holds(delivery.channel, at)) {
            return false;
        }
        delivery.attempts++;
        if (delivery.channel.attempt()) {
            record(outboxes, delivery);
            return true;
        }
        if (delivery.spent()) {
            record(givenUp, delivery);
        } else {
            delivery.due = at + Delivery.RETRY_AFTER;
        }
        return false;
    }

    private static void record(Map<String, List<String>> book, Delivery delivery) {
        book.computeIfAbsent(delivery.user, key -> new ArrayList<>()).add(delivery.line());
    }

    int pending(String user) {
        int count = 0;
        for (Delivery delivery : waiting) {
            if (delivery.user.equals(user)) {
                count++;
            }
        }
        return count;
    }

    List<String> outbox(String user) {
        return new ArrayList<>(outboxes.getOrDefault(user, new ArrayList<>()));
    }

    List<String> failed(String user) {
        return new ArrayList<>(givenUp.getOrDefault(user, new ArrayList<>()));
    }
}
