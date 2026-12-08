/** Reads the balance of the account in the machine. */
class BalanceInquiry implements Transaction<Long> {
    public Long execute(Account account, CashBox cash) {
        return account.balance;
    }
}
