import java.util.HashMap;
import java.util.Map;

/** The drinks on offer and their prices. */
class Menu {
    private final Map<String, Recipe> recipes = new HashMap<>();
    private final Map<String, Integer> prices = new HashMap<>();

    boolean add(Recipe recipe) {
        if (recipes.containsKey(recipe.name)) {
            return false;
        }
        recipes.put(recipe.name, recipe);
        return true;
    }

    Recipe find(String name) {
        return recipes.get(name);
    }

    boolean setPrice(String name, int cents) {
        if (!recipes.containsKey(name) || cents < 0) {
            return false;
        }
        prices.put(name, cents);
        return true;
    }

    int priceOf(String name) {
        return prices.getOrDefault(name, 0);
    }
}
