import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/** Owns the root folder, walks a path to its entry, and checks every refusal before changing anything. */
class FileTree {
    private final Directory root = new Directory("");

    Entry resolve(Path path) {
        Entry at = root;
        for (String part : path.parts) {
            Directory folder = at.asDirectory();
            if (folder == null) {
                return null;
            }
            at = folder.child(part);
            if (at == null) {
                return null;
            }
        }
        return at;
    }

    private Directory folderAt(Path path) {
        Entry entry = resolve(path);
        return entry == null ? null : entry.asDirectory();
    }

    boolean mkdir(String text) {
        Path path = Path.parse(text);
        if (path == null || resolve(path) != null) {
            return false;
        }
        Directory at = root;
        for (String part : path.parts) {
            Entry following = at.child(part);
            if (following == null) {
                following = new Directory(part);
                at.add(following);
            }
            at = following.asDirectory();
            if (at == null) {
                return false;
            }
        }
        return true;
    }

    boolean writeFile(String text, String content) {
        Path path = Path.parse(text);
        if (path == null || path.isRoot()) {
            return false;
        }
        Directory parent = folderAt(path.parent());
        if (parent == null) {
            return false;
        }
        Entry existing = parent.child(path.name());
        if (existing == null) {
            parent.add(new File(path.name(), content));
            return true;
        }
        File file = existing.asFile();
        if (file == null) {
            return false;
        }
        file.content = content;
        return true;
    }

    String readFile(String text) {
        Path path = Path.parse(text);
        Entry entry = path == null ? null : resolve(path);
        File file = entry == null ? null : entry.asFile();
        return file == null ? "" : file.content;
    }

    List<String> list(String text) {
        Path path = Path.parse(text);
        Entry entry = path == null ? null : resolve(path);
        return entry == null ? new ArrayList<>() : entry.listing();
    }

    boolean remove(String text) {
        Path path = Path.parse(text);
        if (path == null || path.isRoot()) {
            return false;
        }
        Directory parent = folderAt(path.parent());
        return parent != null && parent.remove(path.name()) != null;
    }

    boolean move(String sourceText, String targetText) {
        Path source = Path.parse(sourceText);
        Path target = Path.parse(targetText);
        if (source == null || target == null || source.isRoot() || target.isRoot() || target.within(source)) {
            return false;
        }
        Directory origin = folderAt(source.parent());
        Directory destination = folderAt(target.parent());
        if (origin == null || destination == null) {
            return false;
        }
        Entry entry = origin.child(source.name());
        if (entry == null || destination.child(target.name()) != null) {
            return false;
        }
        origin.remove(source.name());
        entry.name = target.name();
        destination.add(entry);
        return true;
    }

    long size(String text) {
        Path path = Path.parse(text);
        Entry entry = path == null ? null : resolve(path);
        return entry == null ? -1 : entry.size();
    }

    List<String> find(String text, String name) {
        Path path = Path.parse(text);
        Directory folder = path == null ? null : folderAt(path);
        List<String> out = new ArrayList<>();
        if (folder == null) {
            return out;
        }
        folder.collect(path.text(), name, out);
        Collections.sort(out);
        return out;
    }
}
