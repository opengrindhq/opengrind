interface FeePolicy {
    /** The fee added to an order that has just defaulted. */
    long feeFor(Order order);
}
