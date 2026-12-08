/** The dealer also draws on a soft 17, one with an ace counted as 11. */
class HitSoft17 implements DealerRule {
    @Override
    public boolean hits(Hand hand) {
        return hand.total() < 17 || (hand.total() == 17 && hand.soft());
    }
}
