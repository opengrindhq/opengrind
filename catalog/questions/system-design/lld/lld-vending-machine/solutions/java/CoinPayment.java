import java.util.ArrayList;
import java.util.List;

/** The coins put in for the sale in progress. Pays a price from them and gives change from the box. */
class CoinPayment implements Payment {
    private final CoinBox box;
    private final List<Integer> inserted = new ArrayList<>();

    CoinPayment(CoinBox box) {
        this.box = box;
    }

    boolean insert(int coin) {
        if (!CoinBox.isCoin(coin)) {
            return false;
        }
        inserted.add(coin);
        return true;
    }

    int total() {
        int sum = 0;
        for (int coin : inserted) {
            sum += coin;
        }
        return sum;
    }

    int refund() {
        int total = total();
        inserted.clear();
        return total;
    }

    @Override
    public boolean canPay(int price) {
        return total() >= price && box.canMake(total() - price, inserted);
    }

    @Override
    public int pay(int price) {
        int change = total() - price;
        for (int coin : inserted) {
            box.add(coin, 1);
        }
        inserted.clear();
        box.giveChange(change);
        return change;
    }
}
