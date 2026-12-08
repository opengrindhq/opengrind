/** Mostly non-refundable: gives back a quarter, rounded down. */
class Saver implements FareRule {
    @Override
    public int refund(int paid) {
        return (int) ((long) paid * 25 / 100);
    }
}
