/** What every kind of field can do. A kind decides what a position and its data mean. */
interface Field {
    long size();

    /** Up to count items from position, or the empty string when there is nothing to read. */
    String read(long position, long count);

    /** False, with nothing changed, when the position or the data is not allowed. */
    boolean write(long position, String data);

    /** The new value, or -1 with nothing changed. Only a counter accepts it. */
    long increment(long delta);

    Field copy();
}
