/** A flat fee for bringing the food. */
class DeliveryFee implements PriceRule {
    int cents = 0;

    public void apply(Order order, Bill bill) {
        if (cents > 0) bill.add("delivery", cents);
    }
}
