import java.util.ArrayList;
import java.util.List;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * Reads the zone file the operations team's map tool exports.
 *
 * <p>One zone per line: its id, then its corners as x,y pairs in kilometres, split by spaces:
 *
 * <pre>
 * old-town   0,0 0.8,0 0.8,0.6 0,0.6
 * harbour    1.25,-0.4 2.5,-0.4 2.5,0.75
 * </pre>
 *
 * <p>A coordinate has at most three places after the point, since the map is kept in whole metres.
 * Blank lines and lines starting with '#' are skipped.
 */
final class MapFile {
    /** One zone as the file lists it. */
    static final class Entry {
        final String zone;
        final int[][] corners;

        Entry(String zone, int[][] corners) {
            this.zone = zone;
            this.corners = corners;
        }
    }

    private static final Pattern KILOMETRES = Pattern.compile("([+-]?)(\\d+)(?:\\.(\\d{1,3}))?");

    private MapFile() {}

    /** A coordinate in kilometres, such as "-1.25", as whole metres: -1250. */
    static int metres(String text) {
        Matcher found = KILOMETRES.matcher(text);
        if (!found.matches()) {
            throw new ZoneChecks.ZoneError("not a coordinate: " + text);
        }
        String fraction = found.group(3) == null ? "" : found.group(3);
        int value = Integer.parseInt(found.group(2)) * 1000 + Integer.parseInt((fraction + "000").substring(0, 3));
        return found.group(1).equals("-") ? -value : value;
    }

    /** The zones in the order the file lists them, corners as {x, y} in metres. */
    static List<Entry> readZones(String text) {
        List<Entry> zones = new ArrayList<>();
        String[] lines = text.split("\\R");
        for (int i = 0; i < lines.length; i++) {
            String line = lines[i].strip();
            if (line.isEmpty() || line.startsWith("#")) {
                continue;
            }
            String[] fields = line.split("\\s+");
            int[][] corners = new int[fields.length - 1][];
            for (int j = 1; j < fields.length; j++) {
                int comma = fields[j].indexOf(',');
                if (comma < 0) {
                    throw new ZoneChecks.ZoneError("line " + (i + 1) + ": a corner is x,y, not " + fields[j]);
                }
                try {
                    corners[j - 1] = new int[] {metres(fields[j].substring(0, comma)), metres(fields[j].substring(comma + 1))};
                } catch (ZoneChecks.ZoneError e) {
                    throw new ZoneChecks.ZoneError("line " + (i + 1) + ": " + e.getMessage());
                }
            }
            zones.add(new Entry(fields[0], corners));
        }
        return zones;
    }
}
