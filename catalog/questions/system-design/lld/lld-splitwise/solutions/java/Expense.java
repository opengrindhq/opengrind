import java.util.Map;

class Expense {
    final int id;
    final String payer;
    final long amount;
    /** Person to cents, finished and adding up to the amount. */
    final Map<String, Long> shares;
    boolean live = true;

    Expense(int id, String payer, long amount, Map<String, Long> shares) {
        this.id = id;
        this.payer = payer;
        this.amount = amount;
        this.shares = shares;
    }
}
