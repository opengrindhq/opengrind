import java.util.HashMap;
import java.util.Map;

/** Turns a cart into an exact total: a rule for each product, then one rule for the whole order. */
class Pricing {
    private final Map<String, DiscountRule> rules = new HashMap<>();
    private long spendMin = 0;
    private long spendOff = 0;

    void setRule(String sku, DiscountRule rule) {
        if (rule == null) {
            rules.remove(sku);
        } else {
            rules.put(sku, rule);
        }
    }

    void setSpendOff(long minCents, long offCents) {
        spendMin = minCents;
        spendOff = offCents;
    }

    long total(Cart cart, Catalog catalog) {
        long subtotal = 0;
        for (Map.Entry<String, Integer> line : cart.lines.entrySet()) {
            long price = catalog.find(line.getKey()).price;
            DiscountRule rule = rules.get(line.getKey());
            subtotal += rule == null ? price * line.getValue() : rule.cost(price, line.getValue());
        }
        if (spendOff > 0 && subtotal >= spendMin) {
            return Math.max(0L, subtotal - spendOff);
        }
        return subtotal;
    }
}
