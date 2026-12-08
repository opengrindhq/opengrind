/** Takes the order's offer off the items. */
class OfferDiscount implements PriceRule {
    public void apply(Order order, Bill bill) {
        if (order.offer != null) {
            long discount = order.offer.discountOn(order.subtotal);
            if (discount > 0) bill.add("offer", -discount);
        }
    }
}
