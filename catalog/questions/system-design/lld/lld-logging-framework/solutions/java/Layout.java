/** Turns one event into the line a destination writes. */
interface Layout {
    String format(LogEvent event);
}
