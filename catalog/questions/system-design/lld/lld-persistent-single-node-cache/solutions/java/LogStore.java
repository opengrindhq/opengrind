import java.util.ArrayList;
import java.util.List;

/** A log on disk, kept here as a list. Changes go on the end, and a half-written tail is dropped when it is read back. */
class LogStore implements Store {
    private final List<Change> changes = new ArrayList<>();
    private boolean tornTail = false;

    @Override
    public void append(Change change) {
        changes.add(change);
    }

    @Override
    public void appendTorn() {
        tornTail = true;
    }

    @Override
    public List<Change> load() {
        tornTail = false;
        return new ArrayList<>(changes);
    }

    @Override
    public void replace(List<Change> newChanges) {
        changes.clear();
        changes.addAll(newChanges);
        tornTail = false;
    }

    @Override
    public int length() {
        return changes.size();
    }
}
