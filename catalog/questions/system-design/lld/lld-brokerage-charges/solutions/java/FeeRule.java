/** Works out one charge for a trade, given its value and the charges already worked out for it. */
interface FeeRule {
    long amount(long value, Breakdown sofar);
}
