/** Up to the whole price, over 3 to 24 months. */
class ShortLoan implements LoanKind {
    public boolean accepts(long amount, int months, long price) {
        return amount > 0 && amount <= price && months >= 3 && months <= 24;
    }
}
