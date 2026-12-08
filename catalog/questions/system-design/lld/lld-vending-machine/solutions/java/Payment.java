/** One way to pay for an item. */
interface Payment {
    /** Whether this covers the price, change included. */
    boolean canPay(int price);

    /** Takes the price and returns what the customer is told: change for coins, the balance left for a card. */
    int pay(int price);
}
