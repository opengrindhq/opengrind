import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Every channel, in the order deliveries go out. */
class Channels {
    final List<Channel> inOrder = new ArrayList<>();
    private final Map<String, Channel> byName = new HashMap<>();

    Channels() {
        add("email", false);
        add("push", true);
        add("text", true);
    }

    boolean add(String name, boolean interrupts) {
        if (name.isEmpty() || byName.containsKey(name)) {
            return false;
        }
        Channel channel = new Channel(name, interrupts);
        inOrder.add(channel);
        byName.put(name, channel);
        return true;
    }

    Channel get(String name) {
        return byName.get(name);
    }

    void failNext(String name, int count) {
        Channel channel = byName.get(name);
        if (channel != null && count >= 0) {
            channel.failNext(count);
        }
    }
}
