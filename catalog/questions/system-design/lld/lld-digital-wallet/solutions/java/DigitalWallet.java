import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class DigitalWallet {
    private final Wallets wallets = new Wallets();
    private final Ledger ledger = new Ledger();
    private final Payments payments = new Payments(wallets, ledger);

    public DigitalWallet() {
    }

    public String createWallet(String owner) {
        return wallets.create(owner);
    }

    public long balance(String wallet) {
        Wallet found = wallets.find(wallet);
        return found == null ? 0 : found.balance;
    }

    public boolean linkCard(String wallet, String card) {
        return wallets.linkCard(wallet, card);
    }

    public boolean topUp(String wallet, String card, long paisa) {
        return payments.topUp(wallet, card, paisa);
    }

    public String transfer(String source, String target, long paisa, String ref) {
        return payments.transfer(source, target, paisa, ref);
    }

    public List<String> history(String wallet) {
        if (wallets.find(wallet) == null) {
            return new ArrayList<>();
        }
        return ledger.history(wallet);
    }

    public List<String> failures() {
        return payments.failures();
    }

    public boolean booksBalance() {
        return payments.booksBalance();
    }

    public String beginTransfer(String thread, String source, String target, long paisa, String ref) {
        return payments.beginTransfer(thread, source, target, paisa, ref);
    }

    public String commitTransfer(String thread) {
        return payments.commitTransfer(thread);
    }

    public long version(String wallet) {
        Wallet found = wallets.find(wallet);
        return found == null ? 0 : found.version;
    }
}
