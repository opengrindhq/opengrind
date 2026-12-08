/** Refundable: gives back everything that was paid. */
class Flex implements FareRule {
    @Override
    public int refund(int paid) {
        return paid;
    }
}
