import java.util.List;

/**
 * Says how many of a caller's recent requests count, and how long until one more would be allowed.
 * The times are those of the allowed requests, oldest first, and none is later than at.
 */
interface WindowRule {
    int used(List<Long> times, long at, long window);

    /** Seconds until a request would be allowed. Called only when used is at least limit and limit is above 0. */
    long wait(List<Long> times, long at, long window, int limit);
}
