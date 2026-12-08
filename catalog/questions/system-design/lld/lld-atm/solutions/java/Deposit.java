/** Puts notes into the machine and their value into the account. */
class Deposit implements Transaction<Boolean> {
    private final int note;
    private final int count;

    Deposit(int note, int count) {
        this.note = note;
        this.count = count;
    }

    public Boolean execute(Account account, CashBox cash) {
        if (!cash.load(note, count)) {
            return false;
        }
        account.credit((long) note * count);
        return true;
    }
}
