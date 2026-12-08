import java.util.List;

/** One file or folder in the tree, so callers can treat both the same way. */
abstract class Entry {
    String name;

    Entry(String name) {
        this.name = name;
    }

    Directory asDirectory() {
        return null;
    }

    File asFile() {
        return null;
    }

    abstract long size();

    abstract String label();

    abstract List<String> listing();

    abstract void collect(String at, String wanted, List<String> out);
}
