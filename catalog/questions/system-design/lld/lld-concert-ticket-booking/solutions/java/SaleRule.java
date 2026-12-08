interface SaleRule {
    /** Whether this fan may hold seats at this time. */
    boolean allows(String fan, long at);

    /** Puts a fan on the list of the sale. False if the sale has no list or the fan is on it already. */
    boolean addFan(String fan);
}
