/** One thing a customer can do once the PIN is right. Each kind gives its own answer type. */
interface Transaction<R> {
    R execute(Account account, CashBox cash);
}
