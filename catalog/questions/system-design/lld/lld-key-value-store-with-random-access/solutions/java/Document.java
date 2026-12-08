import java.util.HashMap;
import java.util.Map;

/** One key's record: its fields by name. */
class Document {
    private final Map<String, Field> fields = new HashMap<>();

    Field field(String name) {
        return fields.get(name);
    }

    void put(String name, Field field) {
        fields.put(name, field);
    }
}
