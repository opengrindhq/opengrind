import java.util.List;
import java.util.Map;

/** The class the tests call. It only passes calls along and turns an invalid request into -1 or false. */
class ExpenseBook {
    private final Ledger ledger = new Ledger();

    public ExpenseBook() {
    }

    public int addExpense(String payer, long amount, List<String> people) {
        return log(payer, amount, Splits.equal(payer, amount, people));
    }

    public int addExpenseExact(String payer, long amount, List<String> people, List<Long> shares) {
        return log(payer, amount, Splits.exact(payer, amount, people, shares));
    }

    public int addExpensePercent(String payer, long amount, List<String> people, List<Integer> percents) {
        return log(payer, amount, Splits.percent(payer, amount, people, percents));
    }

    public long balance(String person) {
        return ledger.balance(person);
    }

    public long owes(String debtor, String creditor) {
        return ledger.owes(debtor, creditor);
    }

    public boolean deleteExpense(int id) {
        return ledger.reverse(id);
    }

    public List<String> simplify() {
        return Settlement.payments(ledger.balances());
    }

    private int log(String payer, long amount, Map<String, Long> shares) {
        return shares == null ? -1 : ledger.record(payer, amount, shares);
    }
}
