/** The rule of one kind of loan: whether an amount and a length are allowed for a price. */
interface LoanKind {
    boolean accepts(long amount, int months, long price);
}
