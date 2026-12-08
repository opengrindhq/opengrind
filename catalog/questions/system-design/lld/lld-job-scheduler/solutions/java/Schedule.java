/** When a job is due: its first time, and the next time after any given time. */
interface Schedule {
    boolean valid();

    long first();

    /** The first due time later than this one, or -1 when there is none. */
    long nextAfter(long time);
}
