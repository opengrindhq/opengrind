import java.util.ArrayList;
import java.util.Collection;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Every zone the service knows, and which one a point belongs to. */
final class ZoneRegistry {
    private final Map<String, Zone> zones = new LinkedHashMap<>(); // in the order they were added

    Zone add(String zoneId, int[][] corners) {
        ZoneChecks.checkZone(zoneId, corners, zones);
        Zone zone = new Zone(zoneId, corners);
        zones.put(zoneId, zone);
        return zone;
    }

    Zone get(String zoneId) {
        return zones.get(zoneId);
    }

    /** Every zone the point (x, y) is in. */
    List<Zone> containing(int x, int y) {
        List<Zone> found = new ArrayList<>();
        for (Zone zone : zones.values()) {
            if (zone.contains(x, y)) {
                found.add(zone);
            }
        }
        return found;
    }

    /**
     * The zone the point (x, y) belongs to, or null when no zone covers it.
     *
     * <p>Zones may overlap, as when a campus has its own zone inside a district's. The smaller zone
     * is the more specific one, so it wins; of two the same size, the smaller id wins.
     */
    Zone find(int x, int y) {
        Zone best = null;
        for (Zone zone : containing(x, y)) {
            if (best == null || zone.size < best.size
                    || (zone.size == best.size && zone.id.compareTo(best.id) < 0)) {
                best = zone;
            }
        }
        return best;
    }

    /**
     * The other zones whose box overlaps this zone's: the ones to look at by eye when a zone is
     * drawn, in case two kitchens now share a street they shouldn't.
     */
    List<String> near(String zoneId) {
        Zone zone = zones.get(zoneId);
        List<String> out = new ArrayList<>();
        for (Zone other : zones.values()) {
            if (other != zone && other.box.overlaps(zone.box)) {
                out.add(other.id);
            }
        }
        return out;
    }

    int size() {
        return zones.size();
    }

    Collection<Zone> all() {
        return zones.values();
    }
}
