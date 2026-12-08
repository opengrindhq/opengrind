import java.util.List;

/** The class the tests call. It only passes calls along to the tree. */
class FileSystem {
    private final FileTree tree = new FileTree();

    public FileSystem() {
    }

    public boolean mkdir(String path) {
        return tree.mkdir(path);
    }

    public boolean writeFile(String path, String content) {
        return tree.writeFile(path, content);
    }

    public String readFile(String path) {
        return tree.readFile(path);
    }

    public List<String> ls(String path) {
        return tree.list(path);
    }

    public boolean remove(String path) {
        return tree.remove(path);
    }

    public boolean move(String source, String target) {
        return tree.move(source, target);
    }

    public long size(String path) {
        return tree.size(path);
    }

    public List<String> find(String path, String name) {
        return tree.find(path, name);
    }
}
