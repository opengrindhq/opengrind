/** An array read only through get and length; the harness builds it and may limit the calls to get. */
class MountainArray {
    private final int[] values;
    private final long limit;
    private long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private RuntimeException overrun;

    MountainArray(int[] values, long limit) {
        this.values = values;
        this.limit = limit;
    }

    public int get(int index) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called get more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
        if (index < 0 || index >= values.length) throw new IndexOutOfBoundsException("get(" + index + ") is out of range");
        return values[index];
    }

    public int length() { return values.length; }
}
