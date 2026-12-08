import java.util.ArrayList;
import java.util.List;

/** Pays an amount in notes, only if the account can afford it and the machine can make it exactly. */
class Withdrawal implements Transaction<List<List<Integer>>> {
    private final long amount;

    Withdrawal(long amount) {
        this.amount = amount;
    }

    public List<List<Integer>> execute(Account account, CashBox cash) {
        if (!account.canPay(amount)) {
            return new ArrayList<>();
        }
        List<List<Integer>> plan = cash.plan(amount);
        if (plan == null) {
            return new ArrayList<>();
        }
        cash.take(plan);
        account.debit(amount);
        return plan;
    }
}
