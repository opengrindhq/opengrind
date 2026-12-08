import java.util.Map;
import java.util.regex.Pattern;

/**
 * What a zone has to look like before the service takes it.
 *
 * <p>Zones come from the operations team's map tool, which has sent half-drawn shapes before. A
 * zone that fails a check is turned away with a ZoneError, and the zones already known stay as
 * they were.
 */
final class ZoneChecks {
    static final int LIMIT = 1_000_000; // metres from the centre, in any direction
    static final Pattern ZONE_ID = Pattern.compile("[a-z0-9]+(?:-[a-z0-9]+)*");

    static final class ZoneError extends IllegalArgumentException {
        ZoneError(String message) {
            super(message);
        }
    }

    private ZoneChecks() {}

    /** Throws ZoneError when the zone can't be taken. {@code known} holds the zones already in use. */
    static void checkZone(String zoneId, int[][] corners, Map<String, Zone> known) {
        if (!ZONE_ID.matcher(zoneId).matches()) {
            throw new ZoneError("not a zone id: " + zoneId);
        }
        if (known.containsKey(zoneId)) {
            throw new ZoneError("zone " + zoneId + " already exists");
        }
        if (corners.length < 3) {
            throw new ZoneError("zone " + zoneId + " has " + corners.length + " corners; it needs at least 3");
        }
        for (int[] corner : corners) {
            if (corner.length != 2) {
                throw new ZoneError("zone " + zoneId + ": a corner is two integers");
            }
            if (Math.abs(corner[0]) > LIMIT || Math.abs(corner[1]) > LIMIT) {
                throw new ZoneError("zone " + zoneId + ": a corner is outside the map");
            }
        }
        for (int i = 0; i + 1 < corners.length; i++) {
            if (same(corners[i], corners[i + 1])) {
                throw new ZoneError("zone " + zoneId + ": a corner twice in a row");
            }
        }
        if (same(corners[0], corners[corners.length - 1])) {
            throw new ZoneError("zone " + zoneId + ": the first corner is repeated at the end");
        }
        if (Geometry.twiceArea(corners) == 0) {
            throw new ZoneError("zone " + zoneId + " encloses nothing");
        }
    }

    private static boolean same(int[] a, int[] b) {
        return a[0] == b[0] && a[1] == b[1];
    }
}
