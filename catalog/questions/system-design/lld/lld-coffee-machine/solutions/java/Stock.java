import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The units left of each ingredient. A recipe is taken whole or not at all. */
class Stock {
    private final Map<String, Integer> levels = new HashMap<>();

    boolean add(String ingredient, int amount) {
        if (ingredient.isEmpty() || amount <= 0) {
            return false;
        }
        levels.put(ingredient, level(ingredient) + amount);
        return true;
    }

    int level(String ingredient) {
        return levels.getOrDefault(ingredient, 0);
    }

    /** The ingredients of the recipe that are short, sorted by name. */
    List<String> shortfall(Recipe recipe) {
        List<String> short_ = new ArrayList<>();
        for (Map.Entry<String, Integer> need : recipe.amounts.entrySet()) {
            if (level(need.getKey()) < need.getValue()) {
                short_.add(need.getKey());
            }
        }
        Collections.sort(short_);
        return short_;
    }

    boolean take(Recipe recipe) {
        if (!shortfall(recipe).isEmpty()) {
            return false;
        }
        for (Map.Entry<String, Integer> need : recipe.amounts.entrySet()) {
            levels.put(need.getKey(), level(need.getKey()) - need.getValue());
        }
        return true;
    }
}
