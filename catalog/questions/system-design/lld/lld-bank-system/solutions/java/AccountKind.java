/** The rules of one kind of account: how low a balance may go and what happens at the end of a period. */
interface AccountKind {
    boolean takesLimit();

    long lowest(Account account);

    /** Changes the balance and returns the history line, or returns null when nothing happens. */
    String closePeriod(Account account, Terms terms);
}
