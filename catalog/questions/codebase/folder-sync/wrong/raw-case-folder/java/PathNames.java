import java.util.Locale;

/**
 * Paths inside a synced folder, as snapshots write them: relative to the folder's top and split by
 * '/', such as "photos/2024/beach.jpg". A file at the top has no '/' in its path, and its folder is
 * the top itself, written "".
 *
 * <p>The backup disk doesn't tell upper case from lower case, so "Photos/Beach.JPG" and
 * "photos/beach.jpg" name the same file there. Code that compares paths compares fold(path); what
 * the plan prints keeps the spelling the snapshot gave.
 */
final class PathNames {
    private PathNames() {}

    /** The form two paths are compared in. */
    static String fold(String path) {
        return path.toLowerCase(Locale.ROOT);
    }

    /** The folder a path is in: "photos/2024/beach.jpg" gives "photos/2024", "notes.txt" gives "". */
    static String parent(String path) {
        int cut = path.lastIndexOf('/');
        return cut >= 0 ? path.substring(0, cut) : "";
    }

    /** The last part of a path: "photos/2024/beach.jpg" gives "beach.jpg". */
    static String name(String path) {
        return path.substring(path.lastIndexOf('/') + 1);
    }

    /** Why a path can't be synced, or null when it can. */
    static String problem(String path) {
        if (path.isEmpty()) {
            return "empty path";
        }
        if (path.startsWith("/")) {
            return "path starts at the root of the disk";
        }
        for (String part : path.split("/", -1)) {
            if (part.isEmpty() || part.equals(".") || part.equals("..")) {
                return "path has a part '" + part + "'";
            }
            for (int i = 0; i < part.length(); i++) {
                char c = part.charAt(i);
                boolean allowed = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')
                        || c == '.' || c == '_' || c == '-';
                if (!allowed) {
                    return "path has a character snapshots don't write";
                }
            }
        }
        return null;
    }
}
