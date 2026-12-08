/** One side of a movement of money: an account, a signed amount and the history line. */
class Entry {
    final String account;
    final long paisa;
    final String line;

    Entry(String account, long paisa, String line) {
        this.account = account;
        this.paisa = paisa;
        this.line = line;
    }
}
