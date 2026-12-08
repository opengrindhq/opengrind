import java.util.ArrayList;
import java.util.Collection;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Every zone the service knows, and which one a point belongs to. */
final class ZoneRegistry {
    /**
     * The side of one square of the lookup grid, in metres. A zone is listed in every square its box
     * reaches, so a point only has to be tested against the zones listed in its own square.
     */
    static final int CELL = 1000;

    /**
     * A zone whose box reaches more squares than this is kept apart and tested on every lookup, so a
     * zone as big as the map doesn't fill millions of squares.
     */
    static final long WIDE = 4096;

    private final Map<String, Zone> zones = new LinkedHashMap<>(); // in the order they were added
    private final Map<Long, List<Zone>> grid = new HashMap<>(); // square -> the zones whose box reaches it
    private final List<Zone> wide = new ArrayList<>(); // zones too big to list square by square

    /** One key per grid square. Floor division, so a square of negative coordinates is as wide as any other. */
    private static long square(int x, int y) {
        long column = Math.floorDiv(x, CELL);
        long row = Math.floorDiv(y, CELL);
        return (column << 32) ^ (row & 0xffffffffL);
    }

    Zone add(String zoneId, int[][] corners) {
        ZoneChecks.checkZone(zoneId, corners, zones);
        Zone zone = new Zone(zoneId, corners);
        zones.put(zoneId, zone);
        Box box = zone.box;
        long squares = (long) (Math.floorDiv(box.maxX, CELL) - Math.floorDiv(box.minX, CELL) + 1)
                * (Math.floorDiv(box.maxY, CELL) - Math.floorDiv(box.minY, CELL) + 1);
        if (squares > WIDE) {
            wide.add(zone);
            return zone;
        }
        for (int column = Math.floorDiv(box.minX, CELL); column <= Math.floorDiv(box.maxX, CELL); column++) {
            for (int row = Math.floorDiv(box.minY, CELL); row <= Math.floorDiv(box.maxY, CELL); row++) {
                grid.computeIfAbsent(square(column * CELL, row * CELL), k -> new ArrayList<>()).add(zone);
            }
        }
        return zone;
    }

    Zone get(String zoneId) {
        return zones.get(zoneId);
    }

    /** Every zone the point (x, y) is in. */
    List<Zone> containing(int x, int y) {
        List<Zone> found = new ArrayList<>();
        for (Zone zone : wide) {
            if (zone.contains(x, y)) {
                found.add(zone);
            }
        }
        for (Zone zone : grid.getOrDefault(square(x, y), List.of())) {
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
            if (best == null || zone.size > best.size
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
