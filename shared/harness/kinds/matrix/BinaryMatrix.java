import java.util.*;

/** A 0/1 matrix read only through get and dimensions; the harness builds it and may limit the calls to get. */
class BinaryMatrix {
    private final int[][] rows;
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

    BinaryMatrix(int[][] rows, long limit) {
        this.rows = rows;
        this.limit = limit;
    }

    public int get(int row, int col) {
        count("get");
        if (row < 0 || row >= rows.length || col < 0 || col >= rows[row].length) throw new IndexOutOfBoundsException("get(" + row + ", " + col + ") is out of range");
        return rows[row][col];
    }

    /** {rows, columns}. */
    public List<Integer> dimensions() { return Arrays.asList(rows.length, rows.length == 0 ? 0 : rows[0].length); }
}
