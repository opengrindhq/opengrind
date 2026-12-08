interface FareRule {
    /** How many cents come back for a booking that paid this much. */
    int refund(int paid);
}
