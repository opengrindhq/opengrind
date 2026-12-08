import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** A JSON object; keys keep the order they were added in. */
class Obj implements Value {
    final Map<String, Value> fields = new LinkedHashMap<>();

    @Override
    public Obj copy() {
        Obj made = new Obj();
        for (Map.Entry<String, Value> e : fields.entrySet()) {
            made.fields.put(e.getKey(), e.getValue().copy());
        }
        return made;
    }

    @Override
    public String render() {
        StringBuilder out = new StringBuilder("{");
        for (Map.Entry<String, Value> e : fields.entrySet()) {
            if (out.length() > 1) {
                out.append(',');
            }
            out.append('"').append(e.getKey()).append('"').append(':').append(e.getValue().render());
        }
        return out.append('}').toString();
    }

    /** The object at the end of these keys, made if missing, or null if a key leads into something that is not an object. */
    Obj walk(List<String> keys) {
        Obj at = this;
        for (String key : keys) {
            Value next = at.fields.get(key);
            if (next == null) {
                Obj made = new Obj();
                at.fields.put(key, made);
                at = made;
            } else if (next instanceof Obj) {
                at = (Obj) next;
            } else {
                return null;
            }
        }
        return at;
    }
}
