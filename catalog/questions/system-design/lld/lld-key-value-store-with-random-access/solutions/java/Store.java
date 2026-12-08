import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Owns every record by key, and finds the field a call is about. */
class Store {
    private final Map<String, Document> documents = new HashMap<>();

    boolean create(String key) {
        if (key.isEmpty() || documents.containsKey(key)) {
            return false;
        }
        documents.put(key, new Document());
        return true;
    }

    boolean addField(String key, String name, String kind) {
        Document document = documents.get(key);
        if (document == null || name.isEmpty() || document.field(name) != null) {
            return false;
        }
        Field field = FieldKinds.make(kind);
        if (field == null) {
            return false;
        }
        document.put(name, field);
        return true;
    }

    Field field(String key, String name) {
        Document document = documents.get(key);
        return document == null ? null : document.field(name);
    }

    void replace(String key, String name, Field field) {
        documents.get(key).put(name, field);
    }

    boolean apply(List<List<String>> ops) {
        return new Transaction(this).run(ops);
    }
}
