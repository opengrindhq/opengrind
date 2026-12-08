import java.util.ArrayList;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** The one place where balances change, so every rule is checked once. */
class Ledger {
    private final Map<String, Account> accounts = new LinkedHashMap<>();
    private final Set<Integer> ended = new HashSet<>();
    private Terms terms = new Terms(0, 0);

    String open(String owner, String kindName) {
        AccountKind kind = "checking".equals(kindName) ? new Checking() : "savings".equals(kindName) ? new Savings() : null;
        if (owner.isEmpty() || kind == null) return "";
        String id = "A-" + (accounts.size() + 1);
        accounts.put(id, new Account(id, owner, kind));
        return id;
    }

    boolean deposit(String id, long cents) {
        Account account = accounts.get(id);
        if (account == null || account.frozen || cents <= 0) return false;
        account.balance += cents;
        account.history.add("deposit " + cents);
        return true;
    }

    boolean withdraw(String id, long cents) {
        Account account = accounts.get(id);
        if (account == null || account.frozen || cents <= 0 || !account.canPay(cents)) return false;
        account.balance -= cents;
        account.history.add("withdraw " + cents);
        return true;
    }

    boolean transfer(String sourceId, String targetId, long cents) {
        Account source = accounts.get(sourceId);
        Account target = accounts.get(targetId);
        if (source == null || target == null || source == target || cents <= 0) return false;
        if (source.frozen || target.frozen || !source.canPay(cents)) return false;
        source.balance -= cents;
        target.balance += cents;
        source.history.add("out " + cents + " " + target.id);
        target.history.add("in " + cents + " " + source.id);
        return true;
    }

    long balance(String id) {
        Account account = accounts.get(id);
        return account == null ? 0 : account.balance;
    }

    List<String> history(String id) {
        Account account = accounts.get(id);
        return account == null ? new ArrayList<>() : new ArrayList<>(account.history);
    }

    boolean setLimit(String id, long cents) {
        Account account = accounts.get(id);
        if (account == null || !account.kind.takesLimit() || cents < 0) return false;
        account.limit = cents;
        return true;
    }

    void setTerms(int interestBp, int feeCents) {
        if (interestBp >= 0 && feeCents >= 0) terms = new Terms(interestBp, feeCents);
    }

    int endPeriod(int period) {
        if (period < 1 || !ended.add(period)) return 0;
        int changed = 0;
        for (Account account : accounts.values()) {
            if (account.frozen) continue;
            String line = account.kind.closePeriod(account, terms);
            if (line != null) {
                account.history.add(line);
                changed++;
            }
        }
        return changed;
    }

    boolean setFrozen(String id, boolean frozen) {
        Account account = accounts.get(id);
        if (account == null || account.frozen == frozen) return false;
        account.frozen = frozen;
        return true;
    }
}
