import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class FileSearch {
    private final FileTree tree = new FileTree();
    private final CriteriaBook book = new CriteriaBook();
    private final Criterion anyFile = new AnyFile();

    public FileSearch() {
    }

    public boolean addDir(String path) {
        return tree.addDir(path);
    }

    public boolean addFile(String path, long size) {
        return tree.addFile(path, size);
    }

    public List<String> filesUnder(String root) {
        return tree.walk(root, anyFile);
    }

    public boolean defineExtension(String name, String ext) {
        return book.defineExtension(name, ext);
    }

    public boolean defineName(String name, String text) {
        return book.defineName(name, text);
    }

    public boolean defineSize(String name, long minBytes, long maxBytes) {
        return book.defineSize(name, minBytes, maxBytes);
    }

    public List<String> search(String root, String criterion) {
        Criterion found = book.get(criterion);
        return found == null ? new ArrayList<>() : tree.walk(root, found);
    }

    public boolean defineAnd(String name, String first, String second) {
        return book.defineAnd(name, first, second);
    }

    public boolean defineOr(String name, String first, String second) {
        return book.defineOr(name, first, second);
    }

    public boolean defineNot(String name, String other) {
        return book.defineNot(name, other);
    }

    public boolean setReadable(String path, boolean readable) {
        return tree.setReadable(path, readable);
    }

    public List<String> unreadableUnder(String root) {
        return tree.unreadableUnder(root);
    }
}
