import java.util.HashMap;
import java.util.Map;

/** Every user's preferences, by name. */
class Recipients {
    private final Map<String, Preferences> users = new HashMap<>();

    boolean add(String user) {
        if (user.isEmpty() || users.containsKey(user)) {
            return false;
        }
        users.put(user, new Preferences());
        return true;
    }

    Preferences get(String user) {
        return users.get(user);
    }

    boolean setChannel(String user, Channel channel, boolean on) {
        Preferences preferences = users.get(user);
        if (preferences == null || channel == null) {
            return false;
        }
        preferences.turn(channel, on);
        return true;
    }

    boolean setQuiet(String user, int start, int end) {
        Preferences preferences = users.get(user);
        if (preferences == null || start < 0 || start >= QuietHours.DAY || end < 0 || end >= QuietHours.DAY) {
            return false;
        }
        preferences.quiet = new QuietHours(start, end);
        return true;
    }
}
