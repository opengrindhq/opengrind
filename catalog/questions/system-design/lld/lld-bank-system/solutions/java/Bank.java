import java.util.List;

/** The class the tests call. It only passes calls along to the ledger. */
class Bank {
    private final Ledger ledger = new Ledger();

    public Bank() {
    }

    public String openAccount(String owner) {
        return ledger.open(owner, "checking");
    }

    public String openAccountOf(String owner, String kind) {
        return ledger.open(owner, kind);
    }

    public boolean deposit(String account, long cents) {
        return ledger.deposit(account, cents);
    }

    public boolean withdraw(String account, long cents) {
        return ledger.withdraw(account, cents);
    }

    public long balance(String account) {
        return ledger.balance(account);
    }

    public boolean transfer(String source, String target, long cents) {
        return ledger.transfer(source, target, cents);
    }

    public List<String> history(String account) {
        return ledger.history(account);
    }

    public boolean setLimit(String account, long cents) {
        return ledger.setLimit(account, cents);
    }

    public void setTerms(int interestBp, int feeCents) {
        ledger.setTerms(interestBp, feeCents);
    }

    public int endPeriod(int period) {
        return ledger.endPeriod(period);
    }

    public boolean freeze(String account) {
        return ledger.setFrozen(account, true);
    }

    public boolean unfreeze(String account) {
        return ledger.setFrozen(account, false);
    }
}
