import java.util.List;

/** The rule that chooses a driver for a rider. */
interface Matcher {
    /** The driver to send, or null if none will do. */
    Driver pick(List<Driver> free, long x, long y);
}
