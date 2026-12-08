import java.util.List;

/** The class the tests call. It only passes calls along and turns nothing into each method's answer. */
class CoffeeMachine {
    private final Menu menu = new Menu();
    private final Stock pantry = new Stock();
    private final Sales till = new Sales();
    private final LowStockWatch watch = new LowStockWatch();
    private final OrderDesk desk = new OrderDesk(menu, pantry, till);

    public CoffeeMachine() {
    }

    public boolean addRecipe(String name, List<String> ingredients, List<Integer> amounts) {
        Recipe recipe = Recipe.of(name, ingredients, amounts);
        return recipe != null && menu.add(recipe);
    }

    public boolean restock(String ingredient, int amount) {
        return pantry.add(ingredient, amount);
    }

    public int stock(String ingredient) {
        return pantry.level(ingredient);
    }

    public boolean brew(String drink) {
        return desk.brew(drink);
    }

    public boolean setPrice(String drink, int cents) {
        return menu.setPrice(drink, cents);
    }

    public int order(String drink, int paid) {
        return desk.order(drink, paid);
    }

    public long sales() {
        return till.total();
    }

    public int sold(String drink) {
        return till.count(drink);
    }

    public boolean setThreshold(String ingredient, int level) {
        return watch.set(ingredient, level);
    }

    public List<String> lowIngredients() {
        return watch.low(pantry);
    }

    public List<String> missing(String drink) {
        return desk.missing(drink);
    }
}
