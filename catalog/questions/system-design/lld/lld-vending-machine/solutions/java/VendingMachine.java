/** The class the tests call. It only passes calls along and turns a refused sale into -1. */
class VendingMachine {
    private final Shelf shelf;
    private final CoinBox box = new CoinBox();
    private final CoinPayment coins = new CoinPayment(box);
    private final Cards cards = new Cards();

    public VendingMachine(int slots) {
        shelf = new Shelf(slots);
    }

    public boolean restock(int slot, int price, int count) {
        return shelf.restock(slot, price, count);
    }

    public boolean insertCoin(int cents) {
        return coins.insert(cents);
    }

    public int credit() {
        return coins.total();
    }

    public int buy(int slot) {
        return told(shelf.sell(slot, coins));
    }

    public int cancel() {
        return coins.refund();
    }

    public int stock(int slot) {
        return shelf.stock(slot);
    }

    public boolean loadCoins(int cents, int count) {
        return box.load(cents, count);
    }

    public int coinCount(int cents) {
        return box.count(cents);
    }

    public boolean topUp(String card, int cents) {
        return cards.topUp(card, cents);
    }

    public int buyWithCard(int slot, String card) {
        return told(shelf.sell(slot, new CardPayment(cards, card)));
    }

    private static int told(Integer answer) {
        return answer == null ? -1 : answer;
    }
}
