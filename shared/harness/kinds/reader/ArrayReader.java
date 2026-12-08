import java.util.*;

/**
 * A hidden array of numbers. query takes four different indices of a 0/1 array: 4 if the values are all
 * equal, 2 if three are, 0 if two and two. compareSub compares the sums of l..r and x..y (inclusive,
 * equally long): 1, 0 or -1.
 */
class ArrayReader {
    private final int[] values;
    private final long limit;
    private long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private RuntimeException overrun;

    private void count(String name) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called " + name + " more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
    }

    ArrayReader(int[] values, long limit) {
        this.values = values;
        this.limit = limit;
    }

    public int length() { return values.length; }

    private int at(int i) {
        if (i < 0 || i >= values.length) throw new IndexOutOfBoundsException("index " + i + " is out of range");
        return values[i];
    }

    public int query(int a, int b, int c, int d) {
        count("query");
        if (new HashSet<>(Arrays.asList(a, b, c, d)).size() != 4) throw new IllegalArgumentException("query needs four different indices");
        int ones = at(a) + at(b) + at(c) + at(d);
        return ones == 0 || ones == 4 ? 4 : ones == 2 ? 0 : 2;
    }

    public int compareSub(int l, int r, int x, int y) {
        count("compareSub");
        if (!(l <= r && x <= y && r - l == y - x)) throw new IllegalArgumentException("compareSub needs two ranges of the same length");
        long left = 0, right = 0;
        for (int i = l; i <= r; i++) left += at(i);
        for (int i = x; i <= y; i++) right += at(i);
        return Long.compare(left, right);
    }
}
