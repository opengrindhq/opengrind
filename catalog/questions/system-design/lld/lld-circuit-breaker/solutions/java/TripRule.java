/** Decides when results seen while closed are bad enough to open the breaker. */
interface TripRule {
    /** Records one result and says whether the breaker should open now. */
    boolean record(boolean failed);

    void reset();
}
