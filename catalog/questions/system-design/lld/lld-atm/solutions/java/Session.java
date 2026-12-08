/** Holds the account of the card in the machine and the state the session is in. */
class Session {
    private SessionState state = new Idle();
    Account account;

    boolean insertCard(Account card) {
        return state.insertCard(this, card);
    }

    boolean enterPin(String pin) {
        return state.enterPin(this, pin);
    }

    boolean eject() {
        return state.eject(this);
    }

    String stateName() {
        return state.name();
    }

    <R> R run(Transaction<R> transaction, CashBox cash, R refused) {
        return state.ready() ? transaction.execute(account, cash) : refused;
    }

    void moveTo(SessionState next, Account account) {
        this.state = next;
        this.account = account;
    }
}
