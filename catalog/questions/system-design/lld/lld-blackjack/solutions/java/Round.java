import java.util.ArrayList;
import java.util.List;

/**
 * One round, from the deal to the payout: the hands in the order they act, and the dealer's hand.
 * It is over once every hand is done and the dealer has played.
 */
class Round {
    private final Shoe shoe;
    private final HouseRules rules;
    final List<Hand> hands = new ArrayList<>();
    final Hand dealer = new Hand(-1, 0, false);
    boolean over = false;

    Round(List<int[]> bets, Shoe shoe, HouseRules rules) {
        this.shoe = shoe;
        this.rules = rules;
        for (int[] b : bets) {
            hands.add(new Hand(b[0], b[1], false));
        }
    }

    void deal() {
        for (int pass = 0; pass < 2; pass++) {
            for (Hand h : hands) {
                h.add(shoe.draw());
            }
            dealer.add(shoe.draw());
        }
        for (Hand h : hands) {
            if (dealer.blackjack() || h.blackjack()) {
                h.done = true;
            }
        }
        advance();
    }

    /** The first hand still to act, or null. */
    Hand current() {
        for (Hand h : hands) {
            if (!h.done) {
                return h;
            }
        }
        return null;
    }

    void hit() {
        Hand h = current();
        h.add(shoe.draw());
        if (h.total() >= 21) {
            h.done = true;
        }
        advance();
    }

    void stand() {
        current().done = true;
        advance();
    }

    void doubleDown() {
        Hand h = current();
        h.bet *= 2;
        h.add(shoe.draw());
        h.done = true;
        advance();
    }

    void split() {
        Hand h = current();
        Hand first = new Hand(h.seat, h.bet, true);
        Hand second = new Hand(h.seat, h.bet, true);
        first.add(h.cards.get(0));
        second.add(h.cards.get(1));
        int i = hands.indexOf(h);
        hands.set(i, first);
        hands.add(i + 1, second);
        for (Hand part : List.of(first, second)) {
            part.add(shoe.draw());
            if (part.cards.get(0).equals("A") || part.total() == 21) {
                part.done = true;
            }
        }
        advance();
    }

    /** When no hand is left to act, the dealer plays, if any hand still needs beating. */
    private void advance() {
        if (current() != null) {
            return;
        }
        boolean waiting = false;
        for (Hand h : hands) {
            waiting = waiting || (!h.busted() && !h.blackjack());
        }
        if (waiting && !dealer.blackjack()) {
            while (rules.dealer.hits(dealer)) {
                dealer.add(shoe.draw());
            }
        }
        over = true;
    }

    /** blackjack, win, push or lose, once the round is over. */
    String outcome(Hand h) {
        if (h.busted()) {
            return "lose";
        }
        if (dealer.blackjack()) {
            return h.blackjack() ? "push" : "lose";
        }
        if (h.blackjack()) {
            return "blackjack";
        }
        if (dealer.busted() || h.total() > dealer.total()) {
            return "win";
        }
        return h.total() == dealer.total() ? "push" : "lose";
    }

    /** The chips that go back to the seat for this hand, its bet included. */
    int payout(Hand h) {
        return switch (outcome(h)) {
            case "blackjack" -> h.bet + rules.blackjackWin(h.bet);
            case "win" -> 2 * h.bet;
            case "push" -> h.bet;
            default -> 0;
        };
    }
}
