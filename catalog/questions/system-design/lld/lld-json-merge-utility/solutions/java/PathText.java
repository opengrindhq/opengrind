import java.util.ArrayList;
import java.util.List;

/** Splits a dotted path into keys and joins a key onto a path. */
final class PathText {
    private PathText() {
    }

    /** The keys of a path, or null if the path is not valid. */
    static List<String> split(String path) {
        if (path.isEmpty()) {
            return null;
        }
        List<String> keys = new ArrayList<>();
        int start = 0;
        for (int i = 0; i <= path.length(); i++) {
            if (i == path.length() || path.charAt(i) == '.') {
                String key = path.substring(start, i);
                if (key.isEmpty() || key.indexOf('"') >= 0 || key.indexOf(92) >= 0) {
                    return null;
                }
                keys.add(key);
                start = i + 1;
            }
        }
        return keys;
    }

    static String join(String path, String key) {
        return path.isEmpty() ? key : path + "." + key;
    }
}
