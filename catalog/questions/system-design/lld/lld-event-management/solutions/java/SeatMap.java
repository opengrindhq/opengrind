import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The seats of one hall in the order they are given out: row A by number, then row B, and so on. */
class SeatMap {
    private final Map<String, Boolean> taken = new LinkedHashMap<>();

    SeatMap(int rows, int perRow) {
        for (int row = 0; row < rows; row++) {
            for (int number = 1; number <= perRow; number++) {
                taken.put("" + (char) ('A' + row) + number, false);
            }
        }
    }

    boolean isFree(String name) {
        Boolean held = taken.get(name);
        return held != null && !held;
    }

    String firstFree() {
        for (Map.Entry<String, Boolean> entry : taken.entrySet()) {
            if (!entry.getValue()) {
                return entry.getKey();
            }
        }
        return "";
    }

    void take(String name) {
        taken.put(name, true);
    }

    void release(String name) {
        taken.put(name, false);
    }

    List<String> freeNames() {
        List<String> names = new ArrayList<>();
        for (Map.Entry<String, Boolean> entry : taken.entrySet()) {
            if (!entry.getValue()) {
                names.add(entry.getKey());
            }
        }
        return names;
    }
}
