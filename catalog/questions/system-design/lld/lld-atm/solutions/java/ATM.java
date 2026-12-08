import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class ATM {
    private final Bank bank = new Bank();
    private final CashBox cashBox = new CashBox();
    private final Session session = new Session();

    public ATM() {
    }

    public boolean addCard(String card, String pin, long balance) {
        return bank.addCard(card, pin, balance);
    }

    public boolean insertCard(String card) {
        return session.insertCard(bank.find(card));
    }

    public boolean enterPin(String pin) {
        return session.enterPin(pin);
    }

    public long balance() {
        return session.run(new BalanceInquiry(), cashBox, -1L);
    }

    public boolean eject() {
        return session.eject();
    }

    public String state() {
        return session.stateName();
    }

    public boolean loadNotes(int note, int count) {
        return cashBox.load(note, count);
    }

    public long machineCash() {
        return cashBox.total();
    }

    public List<List<Integer>> withdraw(long amount) {
        List<List<Integer>> refused = new ArrayList<>();
        return session.run(new Withdrawal(amount), cashBox, refused);
    }

    public boolean deposit(int note, int count) {
        return session.run(new Deposit(note, count), cashBox, false);
    }

    public boolean transfer(String toCard, long amount) {
        return session.run(new Transfer(bank.find(toCard), amount), cashBox, false);
    }
}
