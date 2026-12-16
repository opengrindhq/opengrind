import java.util.ArrayList;
import java.util.List;

class Account {
    final String id;
    final String owner;
    final AccountKind kind;
    long balance = 0;
    long limit = 0;
    boolean frozen = false;
    final List<String> history = new ArrayList<>();

    Account(String id, String owner, AccountKind kind) {
        this.id = id;
        this.owner = owner;
        this.kind = kind;
    }

    boolean canPay(long cents) {
        long left = balance - cents;
        return left < balance && left >= kind.lowest(this); // below zero, a huge amount can wrap round to a large left
    }
}
