import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The named documents, and the only place that changes them. */
class Workspace {
    private final Map<String, Obj> docs = new HashMap<>();

    boolean create(String name) {
        if (name.isEmpty() || docs.containsKey(name)) {
            return false;
        }
        docs.put(name, new Obj());
        return true;
    }

    boolean put(String doc, String path, String literal) {
        Obj root = docs.get(doc);
        List<String> keys = PathText.split(path);
        Scalar value = Scalar.parse(literal);
        if (root == null || keys == null || value == null) {
            return false;
        }
        Obj parent = root.walk(keys.subList(0, keys.size() - 1));
        if (parent == null) {
            return false;
        }
        parent.fields.put(keys.get(keys.size() - 1), value);
        return true;
    }

    boolean push(String doc, String path, String literal) {
        Obj root = docs.get(doc);
        List<String> keys = PathText.split(path);
        Scalar value = Scalar.parse(literal);
        if (root == null || keys == null || value == null) {
            return false;
        }
        Obj parent = root.walk(keys.subList(0, keys.size() - 1));
        if (parent == null) {
            return false;
        }
        String last = keys.get(keys.size() - 1);
        Value existing = parent.fields.get(last);
        if (existing == null) {
            Arr made = new Arr();
            made.items.add(value);
            parent.fields.put(last, made);
            return true;
        }
        if (existing instanceof Arr) {
            ((Arr) existing).items.add(value);
            return true;
        }
        return false;
    }

    String show(String doc) {
        Obj root = docs.get(doc);
        return root == null ? "" : root.render();
    }

    boolean merge(String base, String update, String target, Merger merger) {
        Obj first = docs.get(base);
        Obj second = docs.get(update);
        if (first == null || second == null || target.isEmpty()) {
            return false;
        }
        docs.put(target, merger.merge(first, second));
        return true;
    }
}
