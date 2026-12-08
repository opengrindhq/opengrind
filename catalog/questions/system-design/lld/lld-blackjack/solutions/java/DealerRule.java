/** When the dealer takes another card. */
interface DealerRule {
    boolean hits(Hand hand);
}
