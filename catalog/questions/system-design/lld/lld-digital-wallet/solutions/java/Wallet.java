import java.util.LinkedHashSet;
import java.util.Set;

/** One wallet: its balance, its linked cards, and a version that rises on every change. */
class Wallet {
    final String id;
    final String owner;
    final Set<String> cards = new LinkedHashSet<>();
    long balance = 0;
    long version = 0;

    Wallet(String id, String owner) {
        this.id = id;
        this.owner = owner;
    }

    void change(long delta) {
        balance += delta;
        version++;
    }
}
