/** Pays a price from one card's balance. No coins move. */
class CardPayment implements Payment {
    private final Cards cards;
    private final String card;

    CardPayment(Cards cards, String card) {
        this.cards = cards;
        this.card = card;
    }

    @Override
    public boolean canPay(int price) {
        return cards.has(card) && cards.balanceOf(card) >= price;
    }

    @Override
    public int pay(int price) {
        cards.charge(card, price);
        return cards.balanceOf(card);
    }
}
