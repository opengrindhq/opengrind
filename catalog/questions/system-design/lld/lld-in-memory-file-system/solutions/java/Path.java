import java.util.ArrayList;
import java.util.List;

/** A path cut into its parts, with empty parts, dots and double dots already resolved. */
class Path {
    final List<String> parts;

    Path(List<String> parts) {
        this.parts = parts;
    }

    /** The path, or null if the text is not a valid path. */
    static Path parse(String text) {
        if (!text.startsWith("/")) {
            return null;
        }
        List<String> parts = new ArrayList<>();
        for (String part : text.split("/")) {
            if (part.isEmpty() || part.equals(".")) {
                continue;
            }
            if (part.equals("..")) {
                if (!parts.isEmpty()) {
                    parts.remove(parts.size() - 1);
                }
            } else {
                parts.add(part);
            }
        }
        return new Path(parts);
    }

    boolean isRoot() {
        return parts.isEmpty();
    }

    String name() {
        return parts.isEmpty() ? "" : parts.get(parts.size() - 1);
    }

    Path parent() {
        return parts.isEmpty() ? this : new Path(new ArrayList<>(parts.subList(0, parts.size() - 1)));
    }

    boolean within(Path other) {
        return parts.size() >= other.parts.size() && parts.subList(0, other.parts.size()).equals(other.parts);
    }

    String text() {
        return "/" + String.join("/", parts);
    }
}
