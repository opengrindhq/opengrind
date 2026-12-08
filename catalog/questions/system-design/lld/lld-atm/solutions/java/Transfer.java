/** Moves money to another account. No notes move. */
class Transfer implements Transaction<Boolean> {
    private final Account target;
    private final long amount;

    Transfer(Account target, long amount) {
        this.target = target;
        this.amount = amount;
    }

    public Boolean execute(Account account, CashBox cash) {
        if (target == null || target == account || !account.canPay(amount)) {
            return false;
        }
        account.debit(amount);
        target.credit(amount);
        return true;
    }
}
