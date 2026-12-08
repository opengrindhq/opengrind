/** The dealer draws below 17 and stands on every 17. */
class StandSoft17 implements DealerRule {
    @Override
    public boolean hits(Hand hand) {
        return hand.total() < 17;
    }
}
