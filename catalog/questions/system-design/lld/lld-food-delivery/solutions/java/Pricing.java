import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The offers and the pricing rules, run in order to build a bill. */
class Pricing {
    private final Map<String, Offer> offers = new HashMap<>();
    private final Tax tax = new Tax();
    private final DeliveryFee delivery = new DeliveryFee();
    private final List<PriceRule> rules = List.of(new OfferDiscount(), tax, delivery);

    boolean addOffer(String code, int percent, int capCents) {
        if (code.isEmpty() || percent < 1 || percent > 100 || capCents < 1 || offers.containsKey(code)) return false;
        offers.put(code, new Offer(code, percent, capCents));
        return true;
    }

    Offer offer(String code) {
        return offers.get(code);
    }

    void setTax(int bp) {
        if (bp >= 0) tax.bp = bp;
    }

    void setDeliveryFee(int cents) {
        if (cents >= 0) delivery.cents = cents;
    }

    Bill bill(Order order) {
        Bill bill = new Bill();
        bill.add("items", order.subtotal);
        for (PriceRule rule : rules) {
            rule.apply(order, bill);
        }
        return bill;
    }
}
