/** The bank's record for one card: its PIN, its wrong tries and its balance. */
class Account {
    static final int TRIES = 3;

    final String card;
    final String pin;
    long balance;
    int wrongTries = 0;
    boolean kept = false;

    Account(String card, String pin, long balance) {
        this.card = card;
        this.pin = pin;
        this.balance = balance;
    }

    boolean checkPin(String guess) {
        if (pin.equals(guess)) {
            wrongTries = 0;
            return true;
        }
        wrongTries++;
        if (wrongTries >= TRIES) {
            kept = true;
        }
        return false;
    }

    boolean canPay(long amount) {
        return amount > 0 && amount <= balance;
    }

    void debit(long amount) {
        balance -= amount;
    }

    void credit(long amount) {
        balance += amount;
    }
}
