import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns every wallet, in the order they were opened. */
class Wallets {
    private final Map<String, Wallet> byId = new LinkedHashMap<>();

    String create(String owner) {
        if (owner.isEmpty()) {
            return "";
        }
        String id = "W-" + (byId.size() + 1);
        byId.put(id, new Wallet(id, owner));
        return id;
    }

    Wallet find(String id) {
        return byId.get(id);
    }

    boolean linkCard(String id, String card) {
        Wallet wallet = byId.get(id);
        if (wallet == null || card.isEmpty()) {
            return false;
        }
        return wallet.cards.add(card);
    }

    List<Wallet> all() {
        return new ArrayList<>(byId.values());
    }
}
