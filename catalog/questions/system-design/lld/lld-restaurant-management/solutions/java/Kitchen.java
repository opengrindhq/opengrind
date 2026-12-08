import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** Knows the menu, takes each order key once, and holds the tickets waiting at each station. */
class Kitchen {
    private final Floor floor;
    private final Map<String, String> menu = new HashMap<>();
    private final Set<String> keys = new HashSet<>();
    private final Map<String, List<String>> queues = new HashMap<>();

    Kitchen(Floor floor) {
        this.floor = floor;
    }

    boolean addItem(String item, String station) {
        if (item.isEmpty() || station.isEmpty() || menu.containsKey(item)) {
            return false;
        }
        menu.put(item, station);
        return true;
    }

    List<String> send(String tableName, String key, List<String> items) {
        Table table = floor.table(tableName);
        if (table == null || table.party == null || key.isEmpty() || keys.contains(key) || items.isEmpty()) {
            return new ArrayList<>();
        }
        for (String item : items) {
            if (!menu.containsKey(item)) {
                return new ArrayList<>();
            }
        }
        Map<String, List<String>> byStation = new LinkedHashMap<>();
        for (String item : items) {
            byStation.computeIfAbsent(menu.get(item), s -> new ArrayList<>()).add(item);
        }
        keys.add(key);
        for (Map.Entry<String, List<String>> entry : byStation.entrySet()) {
            queues.computeIfAbsent(entry.getKey(), s -> new ArrayList<>())
                    .add(tableName + ": " + String.join(", ", entry.getValue()));
        }
        return new ArrayList<>(byStation.keySet());
    }

    List<String> queue(String station) {
        List<String> tickets = queues.get(station);
        return tickets == null ? new ArrayList<>() : new ArrayList<>(tickets);
    }

    String complete(String station) {
        List<String> tickets = queues.get(station);
        return tickets == null || tickets.isEmpty() ? "" : tickets.remove(0);
    }
}
