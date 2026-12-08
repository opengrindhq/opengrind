import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** What is known about one request: the user, the tenant and the details. */
class Context {
    final String user;
    final String tenant;
    private final Map<String, String> attributes;

    Context(String user, String tenant, Map<String, String> attributes) {
        this.user = user;
        this.tenant = tenant;
        this.attributes = attributes;
    }

    /** Details are key=value, split at the first equals sign. Entries without a key are ignored, and the last repeat wins. */
    static Context of(String user, String tenant, List<String> pairs) {
        Map<String, String> attributes = new HashMap<>();
        for (String pair : pairs) {
            int at = pair.indexOf('=');
            if (at > 0) {
                attributes.put(pair.substring(0, at), pair.substring(at + 1));
            }
        }
        return new Context(user, tenant, attributes);
    }

    /** The detail with this key, or null if the request has none. */
    String attribute(String key) {
        return attributes.get(key);
    }
}
