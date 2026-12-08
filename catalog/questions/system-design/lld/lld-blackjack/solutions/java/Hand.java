import java.util.ArrayList;
import java.util.List;

/** Cards held against one bet. An ace counts 11 when that doesn't take the hand over 21, else 1. */
class Hand {
    final int seat;
    int bet;
    final List<String> cards = new ArrayList<>();
    final boolean fromSplit;
    boolean done = false;

    Hand(int seat, int bet, boolean fromSplit) {
        this.seat = seat;
        this.bet = bet;
        this.fromSplit = fromSplit;
    }

    static int value(String card) {
        return switch (card) {
            case "A" -> 1;
            case "J", "Q", "K" -> 10;
            default -> Integer.parseInt(card);
        };
    }

    void add(String card) {
        cards.add(card);
    }

    int hardTotal() {
        int sum = 0;
        for (String c : cards) {
            sum += value(c);
        }
        return sum;
    }

    /** Whether an ace is being counted as 11. */
    boolean soft() {
        return cards.contains("A") && hardTotal() + 10 <= 21;
    }

    int total() {
        return hardTotal() + (soft() ? 10 : 0);
    }

    boolean busted() {
        return total() > 21;
    }

    /** 21 with the first two cards. A hand made by a split never counts as one. */
    boolean blackjack() {
        return cards.size() == 2 && total() == 21 && !fromSplit;
    }

    String text() {
        return String.join(" ", cards);
    }
}
