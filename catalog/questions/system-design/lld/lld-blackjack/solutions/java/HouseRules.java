/** The dealer's rule, a strategy, and the blackjack payout, a ratio. A new rule is a new name here. */
class HouseRules {
    DealerRule dealer = new StandSoft17();
    private int[] pays = {3, 2};

    boolean set(String name) {
        switch (name) {
            case "dealer-stands-soft-17" -> dealer = new StandSoft17();
            case "dealer-hits-soft-17" -> dealer = new HitSoft17();
            case "blackjack-pays-3-2" -> pays = new int[] {3, 2};
            case "blackjack-pays-6-5" -> pays = new int[] {6, 5};
            default -> {
                return false;
            }
        }
        return true;
    }

    /** What a blackjack wins on top of the bet, rounded down. */
    int blackjackWin(int bet) {
        return bet * pays[0] / pays[1];
    }
}
