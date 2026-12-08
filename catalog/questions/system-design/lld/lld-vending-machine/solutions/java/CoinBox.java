import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The coins the machine holds, and the rule for paying change from them. */
class CoinBox {
    /** Largest first, the order change is paid in. */
    static final List<Integer> COINS = List.of(100, 25, 10, 5);

    private final Map<Integer, Integer> counts = new HashMap<>();

    static boolean isCoin(int cents) {
        return COINS.contains(cents);
    }

    boolean load(int coin, int count) {
        if (!isCoin(coin) || count <= 0) {
            return false;
        }
        add(coin, count);
        return true;
    }

    void add(int coin, int count) {
        counts.merge(coin, count, Integer::sum);
    }

    int count(int coin) {
        return counts.getOrDefault(coin, 0);
    }

    /** How many of each coin pay the amount, largest first, or null if that leaves some unpaid. */
    List<Integer> plan(int amount, List<Integer> extra) {
        List<Integer> taken = new ArrayList<>();
        for (int coin : COINS) {
            int take = Math.min(count(coin) + Collections.frequency(extra, coin), amount / coin);
            taken.add(take);
            amount -= take * coin;
        }
        return amount == 0 ? taken : null;
    }

    boolean canMake(int amount, List<Integer> extra) {
        return plan(amount, extra) != null;
    }

    void giveChange(int amount) {
        List<Integer> taken = plan(amount, List.of());
        for (int i = 0; i < COINS.size(); i++) {
            add(COINS.get(i), -taken.get(i));
        }
    }
}
