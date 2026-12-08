import java.util.HashMap;
import java.util.Map;

/** The accounts behind the cards, found by card number. */
class Bank {
    private final Map<String, Account> accounts = new HashMap<>();

    boolean addCard(String card, String pin, long balance) {
        boolean pinOk = pin.matches("[0-9]{4}");
        if (card.isEmpty() || accounts.containsKey(card) || !pinOk || balance < 0) {
            return false;
        }
        accounts.put(card, new Account(card, pin, balance));
        return true;
    }

    Account find(String card) {
        return accounts.get(card);
    }
}
