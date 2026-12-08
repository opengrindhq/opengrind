import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Ledger {
    private final Map<Integer, Expense> expenses = new HashMap<>();
    private int nextId = 1;
    /** Person to cents the group owes them. */
    private final Map<String, Long> totals = new HashMap<>();
    /** (debtor, creditor) to cents, before a pair is netted against each other. */
    private final Map<List<String>, Long> debt = new HashMap<>();

    int record(String payer, long amount, Map<String, Long> shares) {
        Expense expense = new Expense(nextId++, payer, amount, shares);
        expenses.put(expense.id, expense);
        apply(expense, 1);
        return expense.id;
    }

    boolean reverse(int id) {
        Expense expense = expenses.get(id);
        if (expense == null || !expense.live) return false;
        apply(expense, -1);
        expense.live = false;
        return true;
    }

    private void apply(Expense expense, int sign) {
        totals.merge(expense.payer, sign * expense.amount, Long::sum);
        for (Map.Entry<String, Long> share : expense.shares.entrySet()) {
            totals.merge(share.getKey(), -sign * share.getValue(), Long::sum);
            if (!share.getKey().equals(expense.payer)) {
                debt.merge(List.of(share.getKey(), expense.payer), sign * share.getValue(), Long::sum);
            }
        }
    }

    long balance(String person) {
        return totals.getOrDefault(person, 0L);
    }

    long owes(String debtor, String creditor) {
        long forward = debt.getOrDefault(List.of(debtor, creditor), 0L);
        long back = debt.getOrDefault(List.of(creditor, debtor), 0L);
        return Math.max(0, forward - back);
    }

    Map<String, Long> balances() {
        return totals;
    }
}
