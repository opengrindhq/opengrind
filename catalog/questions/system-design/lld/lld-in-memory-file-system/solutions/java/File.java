import java.util.ArrayList;
import java.util.List;

/** A file: a name and its text. */
class File extends Entry {
    String content;

    File(String name, String content) {
        super(name);
        this.content = content;
    }

    @Override
    File asFile() {
        return this;
    }

    @Override
    long size() {
        return content.length();
    }

    @Override
    String label() {
        return name;
    }

    @Override
    List<String> listing() {
        List<String> lines = new ArrayList<>();
        lines.add(name);
        return lines;
    }

    @Override
    void collect(String at, String wanted, List<String> out) {
    }
}
