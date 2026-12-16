import java.util.HashMap;
import java.util.Map;

class Pricing {
    private final Map<String, Integer> centsPerHour = new HashMap<>();

    void setRate(String size, int cents) {
        centsPerHour.put(size, cents);
    }

    int fee(Ticket ticket, long now) {
        long startedHours = (now - ticket.since + 59) / 60;
        return (int) (startedHours * centsPerHour.getOrDefault(ticket.spot.size, 0));
    }
}
