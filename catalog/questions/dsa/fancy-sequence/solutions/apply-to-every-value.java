import java.util.ArrayList;
import java.util.List;

class Fancy {
    private static final long MOD = 1000000007L;
    private final List<Long> values = new ArrayList<>();

    public Fancy() {}

    public void append(int val) {
        values.add((long) val);
    }

    public void addAll(int inc) {
        for (int i = 0; i < values.size(); i++) values.set(i, (values.get(i) + inc) % MOD);
    }

    public void multAll(int m) {
        for (int i = 0; i < values.size(); i++) values.set(i, values.get(i) * m % MOD);
    }

    public int getIndex(int idx) {
        return idx < values.size() ? values.get(idx).intValue() : -1;
    }
}
