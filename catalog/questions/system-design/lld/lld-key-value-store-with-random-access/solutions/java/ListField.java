import java.util.ArrayList;
import java.util.List;

/** Items in order, one position for each item. */
class ListField implements Field {
    private final List<String> items;

    ListField() {
        this(new ArrayList<String>());
    }

    private ListField(List<String> items) {
        this.items = items;
    }

    @Override
    public long size() {
        return items.size();
    }

    @Override
    public String read(long position, long count) {
        if (position < 0 || position >= items.size() || count <= 0) {
            return "";
        }
        int end = count >= items.size() - position ? items.size() : (int) (position + count);
        return String.join(",", items.subList((int) position, end));
    }

    @Override
    public boolean write(long position, String data) {
        if (position < 0 || position > items.size()) {
            return false;
        }
        if (position == items.size()) {
            items.add(data);
        } else {
            items.set((int) position, data);
        }
        return true;
    }

    @Override
    public long increment(long delta) {
        return -1;
    }

    @Override
    public Field copy() {
        return new ListField(new ArrayList<>(items));
    }
}
