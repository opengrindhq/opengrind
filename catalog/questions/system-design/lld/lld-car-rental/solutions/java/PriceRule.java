interface PriceRule {
    /** The total after this rule, given the total so far, the days and the day rate. */
    long adjust(long total, int start, int end, long rate);
}
