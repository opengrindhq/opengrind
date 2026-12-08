/** The sale of a show nobody has set a sale for: anyone, any time. */
class OpenToAll implements SaleRule {
    public boolean allows(String fan, long at) {
        return true;
    }

    public boolean addFan(String fan) {
        return false;
    }
}
