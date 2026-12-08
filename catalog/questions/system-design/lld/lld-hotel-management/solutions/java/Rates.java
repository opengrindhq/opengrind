import java.util.HashMap;
import java.util.Map;

/** The price of one night for each room type. */
class Rates {
    private final Map<String, Integer> centsPerNight = new HashMap<>();

    void setRate(String kind, int cents) {
        if (Room.TYPES.contains(kind) && cents >= 0) {
            centsPerNight.put(kind, cents);
        }
    }

    int of(String kind) {
        return centsPerNight.getOrDefault(kind, 0);
    }
}
