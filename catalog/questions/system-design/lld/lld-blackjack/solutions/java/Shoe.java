import java.util.ArrayList;
import java.util.List;
import java.util.Set;

/** The cards in the order they will be dealt. After the last one it starts again from the first. */
class Shoe {
    private static final Set<String> RANKS = Set.of("A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K");

    private final List<String> cards;
    private int next = 0;

    Shoe(List<String> cards) {
        this.cards = new ArrayList<>(cards);
    }

    static boolean valid(List<String> cards) {
        return !cards.isEmpty() && RANKS.containsAll(cards);
    }

    String draw() {
        String card = cards.get(next);
        next = (next + 1) % cards.size();
        return card;
    }
}
