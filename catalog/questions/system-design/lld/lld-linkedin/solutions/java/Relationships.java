import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** Who is connected to whom, and which requests are waiting. */
class Relationships {
    private final Map<String, Set<String>> links = new HashMap<>();
    private final Map<String, List<String>> requests = new HashMap<>();

    boolean connected(String first, String second) {
        Set<String> names = links.get(first);
        return names != null && names.contains(second);
    }

    boolean isWaiting(String first, String second) {
        List<String> toFirst = requests.get(first);
        List<String> toSecond = requests.get(second);
        return (toFirst != null && toFirst.contains(second)) || (toSecond != null && toSecond.contains(first));
    }

    void request(String sender, String receiver) {
        requests.computeIfAbsent(receiver, k -> new ArrayList<>()).add(sender);
    }

    boolean take(String receiver, String sender) {
        List<String> senders = requests.get(receiver);
        return senders != null && senders.remove(sender);
    }

    void connect(String first, String second) {
        links.computeIfAbsent(first, k -> new HashSet<>()).add(second);
        links.computeIfAbsent(second, k -> new HashSet<>()).add(first);
    }

    boolean disconnect(String first, String second) {
        if (!connected(first, second)) {
            return false;
        }
        links.get(first).remove(second);
        links.get(second).remove(first);
        return true;
    }

    List<String> friendsOf(String name) {
        Set<String> names = links.get(name);
        List<String> sorted = names == null ? new ArrayList<String>() : new ArrayList<String>(names);
        Collections.sort(sorted);
        return sorted;
    }

    List<String> pendingFor(String name) {
        List<String> senders = requests.get(name);
        return senders == null ? new ArrayList<String>() : new ArrayList<String>(senders);
    }
}
