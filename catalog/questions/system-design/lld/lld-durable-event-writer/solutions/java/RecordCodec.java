/** Turns a payload into a record and reads a record back. */
interface RecordCodec {
    String encode(String payload);

    /** The record that starts at this position, or null if it is incomplete or fails its check. */
    Frame decode(String data, int start);
}
