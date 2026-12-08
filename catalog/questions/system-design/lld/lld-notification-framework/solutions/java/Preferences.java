import java.util.HashSet;
import java.util.Set;

/** One user's choices: which channels are on, and when to stay quiet. */
class Preferences {
    final Set<String> channelsOn = new HashSet<>();
    QuietHours quiet = new QuietHours(0, 0);

    Preferences() {
        channelsOn.add("email");
    }

    void turn(Channel channel, boolean on) {
        if (on) {
            channelsOn.add(channel.name);
        } else {
            channelsOn.remove(channel.name);
        }
    }

    boolean wants(Channel channel) {
        return channelsOn.contains(channel.name);
    }

    boolean holds(Channel channel, long at) {
        return channel.interrupts && quiet.covers(at);
    }
}
