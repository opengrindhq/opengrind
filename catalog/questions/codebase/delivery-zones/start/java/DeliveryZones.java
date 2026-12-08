import java.util.Collections;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * Which zone delivers to an address, and how many orders each zone has had.
 *
 * <pre>
 * DeliveryZones zones = new DeliveryZones();
 * zones.addZone("old-town", new int[][] {{0, 0}, {800, 0}, {800, 600}, {0, 600}});
 * zones.zoneAt(400, 300);             // "old-town"
 * zones.placeOrder("o1", 400, 300);   // "old-town"
 * zones.ordersIn("old-town");         // 1
 * </pre>
 */
public class DeliveryZones {
    private final ZoneRegistry registry = new ZoneRegistry();
    private final OrderBook orders = new OrderBook();

    /** Takes a new zone: its id, and its corners in order around it as {x, y} pairs. */
    public void addZone(String zone, int[][] corners) {
        registry.add(zone, corners);
    }

    /** The id of the zone that delivers to (x, y), or "" when none does. */
    public String zoneAt(int x, int y) {
        Zone found = registry.find(x, y);
        return found == null ? "" : found.id;
    }

    /** Records an order for the address (x, y) and returns the zone it went to, or "". */
    public String placeOrder(String order, int x, int y) {
        String zone = zoneAt(x, y);
        orders.record(order, zone);
        return zone;
    }

    /** How many orders the zone has had. */
    public int ordersIn(String zone) {
        return orders.count(zone);
    }

    /** Adds every zone in a file from the map tool, and returns how many there were. */
    public int loadMap(String text) {
        List<MapFile.Entry> zones = MapFile.readZones(text);
        for (MapFile.Entry entry : zones) {
            registry.add(entry.zone, entry.corners);
        }
        return zones.size();
    }

    /** The zones whose box overlaps this zone's, by id. */
    public List<String> neighbours(String zone) {
        List<String> near = registry.near(zone);
        Collections.sort(near);
        return near;
    }

    /** One line about a zone, for the operations team's terminal. */
    public String describe(String zone) {
        Zone found = registry.get(zone);
        if (found == null) {
            return zone + ": no such zone";
        }
        return String.format("%s: %d corners, %.2f km2, %d x %d m, %d orders", found.id, found.corners.length,
                Math.abs(found.areaKm2()), found.box.width(), found.box.height(), orders.count(zone));
    }

    public Map<String, Object> stats() {
        Map<String, Object> stats = new LinkedHashMap<>();
        stats.put("zones", registry.size());
        stats.put("orders", orders.size());
        stats.put("turned_away", orders.turnedAway());
        stats.put("busiest", orders.busiest(3));
        return stats;
    }
}
