/** Tax in basis points on what the bill comes to so far. */
class Tax implements PriceRule {
    int bp = 0;

    public void apply(Order order, Bill bill) {
        long tax = bill.total * bp / 10000;
        if (tax > 0) bill.add("tax", tax);
    }
}
