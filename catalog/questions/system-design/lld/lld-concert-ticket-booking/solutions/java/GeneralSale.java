/** Anyone may hold, from opens up to but not including closes. */
class GeneralSale implements SaleRule {
    private final long opens;
    private final long closes;

    GeneralSale(long opens, long closes) {
        this.opens = opens;
        this.closes = closes;
    }

    public boolean allows(String fan, long at) {
        return at >= opens && at < closes;
    }

    public boolean addFan(String fan) {
        return false;
    }
}
