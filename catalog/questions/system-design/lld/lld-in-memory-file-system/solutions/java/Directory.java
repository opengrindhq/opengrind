import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** A folder: its entries by name, and answers that add up everything inside it. */
class Directory extends Entry {
    private final Map<String, Entry> children = new HashMap<>();

    Directory(String name) {
        super(name);
    }

    @Override
    Directory asDirectory() {
        return this;
    }

    Entry child(String name) {
        return children.get(name);
    }

    void add(Entry entry) {
        children.put(entry.name, entry);
    }

    Entry remove(String name) {
        return children.remove(name);
    }

    List<String> names() {
        List<String> names = new ArrayList<>(children.keySet());
        Collections.sort(names);
        return names;
    }

    @Override
    long size() {
        long total = 0;
        for (Entry child : children.values()) {
            total += child.size();
        }
        return total;
    }

    @Override
    String label() {
        return name + "/";
    }

    @Override
    List<String> listing() {
        List<String> labels = new ArrayList<>();
        for (String name : names()) {
            labels.add(children.get(name).label());
        }
        return labels;
    }

    @Override
    void collect(String at, String wanted, List<String> out) {
        for (String name : names()) {
            String path = (at.equals("/") ? "" : at) + "/" + name;
            if (name.equals(wanted)) {
                out.add(path);
            }
            children.get(name).collect(path, wanted, out);
        }
    }
}
