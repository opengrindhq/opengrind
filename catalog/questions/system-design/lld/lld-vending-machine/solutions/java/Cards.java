import java.util.HashMap;
import java.util.Map;

/** The balance of every prepaid card, by name. */
class Cards {
    private final Map<String, Integer> balances = new HashMap<>();

    boolean topUp(String card, int cents) {
        if (card.isEmpty() || cents <= 0) {
            return false;
        }
        balances.merge(card, cents, Integer::sum);
        return true;
    }

    boolean has(String card) {
        return balances.containsKey(card);
    }

    int balanceOf(String card) {
        return balances.getOrDefault(card, 0);
    }

    void charge(String card, int cents) {
        balances.merge(card, -cents, Integer::sum);
    }
}
