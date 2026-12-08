import java.util.ArrayList;
import java.util.List;

/** Joins the menu, the stock and the sales record for one brew or one sale. */
class OrderDesk {
    private final Menu menu;
    private final Stock stock;
    private final Sales sales;

    OrderDesk(Menu menu, Stock stock, Sales sales) {
        this.menu = menu;
        this.stock = stock;
        this.sales = sales;
    }

    boolean brew(String drink) {
        Recipe recipe = menu.find(drink);
        return recipe != null && stock.take(recipe);
    }

    int order(String drink, int paid) {
        Recipe recipe = menu.find(drink);
        if (recipe == null) {
            return -1;
        }
        int price = menu.priceOf(drink);
        if (paid < price || !stock.take(recipe)) {
            return -1;
        }
        sales.record(drink, price);
        return paid - price;
    }

    List<String> missing(String drink) {
        Recipe recipe = menu.find(drink);
        return recipe == null ? new ArrayList<>() : stock.shortfall(recipe);
    }
}
