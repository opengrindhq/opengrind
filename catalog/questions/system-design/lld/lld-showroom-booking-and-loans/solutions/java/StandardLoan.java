/** Up to 80 percent of the price, over 12 to 84 months. */
class StandardLoan implements LoanKind {
    public boolean accepts(long amount, int months, long price) {
        return amount > 0 && amount * 100 <= price * 80 && months >= 12 && months <= 84;
    }
}
