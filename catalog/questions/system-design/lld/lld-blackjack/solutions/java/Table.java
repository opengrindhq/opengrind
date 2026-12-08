import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/** The seats' chips and bets, the shoe, the house rules, and the round in play or the last one played. */
class Table {
    private final int[] chips;
    private int[] bets;
    private List<List<String>> results = new ArrayList<>();
    private Shoe shoe;
    private final HouseRules rules = new HouseRules();
    private Round round;

    Table(int seats, int startingChips) {
        chips = new int[seats];
        Arrays.fill(chips, startingChips);
        bets = new int[seats];
        clearResults();
    }

    private void clearResults() {
        results = new ArrayList<>();
        for (int s = 0; s < chips.length; s++) {
            results.add(new ArrayList<>());
        }
    }

    private boolean playing() {
        return round != null && !round.over;
    }

    private boolean seatOk(int seat) {
        return seat >= 0 && seat < chips.length;
    }

    boolean loadShoe(List<String> cards) {
        if (playing() || !Shoe.valid(cards)) {
            return false;
        }
        shoe = new Shoe(cards);
        return true;
    }

    boolean bet(int seat, int amount) {
        if (playing() || !seatOk(seat) || bets[seat] > 0 || amount < 1 || amount > chips[seat]) {
            return false;
        }
        chips[seat] -= amount;
        bets[seat] = amount;
        return true;
    }

    boolean deal() {
        List<int[]> placed = new ArrayList<>();
        for (int s = 0; s < bets.length; s++) {
            if (bets[s] > 0) {
                placed.add(new int[] {s, bets[s]});
            }
        }
        if (playing() || placed.isEmpty() || shoe == null) {
            return false;
        }
        bets = new int[chips.length];
        clearResults();
        round = new Round(placed, shoe, rules);
        round.deal();
        settleIfOver();
        return true;
    }

    /** The hand this seat may act on now, or null if it isn't this seat's turn. */
    private Hand acting(int seat) {
        if (!playing()) {
            return null;
        }
        Hand h = round.current();
        return h.seat == seat ? h : null;
    }

    boolean hit(int seat) {
        if (acting(seat) == null) {
            return false;
        }
        round.hit();
        settleIfOver();
        return true;
    }

    boolean stand(int seat) {
        if (acting(seat) == null) {
            return false;
        }
        round.stand();
        settleIfOver();
        return true;
    }

    boolean doubleDown(int seat) {
        Hand h = acting(seat);
        if (h == null || h.cards.size() != 2 || chips[seat] < h.bet) {
            return false;
        }
        chips[seat] -= h.bet;
        round.doubleDown();
        settleIfOver();
        return true;
    }

    boolean split(int seat) {
        Hand h = acting(seat);
        if (h == null || h.cards.size() != 2 || !h.cards.get(0).equals(h.cards.get(1)) || h.fromSplit || chips[seat] < h.bet) {
            return false;
        }
        chips[seat] -= h.bet;
        round.split();
        settleIfOver();
        return true;
    }

    private void settleIfOver() {
        if (!round.over) {
            return;
        }
        for (Hand h : round.hands) {
            chips[h.seat] += round.payout(h);
            results.get(h.seat).add(round.outcome(h));
        }
    }

    boolean setRule(String name) {
        return !playing() && rules.set(name);
    }

    int turn() {
        return playing() ? round.current().seat : -1;
    }

    List<String> hand(int seat) {
        List<String> out = new ArrayList<>();
        if (round == null) {
            return out;
        }
        for (Hand h : round.hands) {
            if (h.seat == seat) {
                out.add(h.text());
            }
        }
        return out;
    }

    String dealer() {
        if (round == null) {
            return "";
        }
        return playing() ? round.dealer.cards.get(0) + " ?" : round.dealer.text();
    }

    int seatChips(int seat) {
        return seatOk(seat) ? chips[seat] : -1;
    }

    List<String> seatResults(int seat) {
        return seatOk(seat) ? new ArrayList<>(results.get(seat)) : new ArrayList<>();
    }

    String phase() {
        return playing() ? "playing" : "betting";
    }
}
