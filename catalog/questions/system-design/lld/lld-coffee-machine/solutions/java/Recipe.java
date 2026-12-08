import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** One drink and what it takes, in whole units of each ingredient. */
class Recipe {
    final String name;
    final Map<String, Integer> amounts;

    Recipe(String name, Map<String, Integer> amounts) {
        this.name = name;
        this.amounts = amounts;
    }

    /** The recipe, or null if the request is not a valid one. */
    static Recipe of(String name, List<String> ingredients, List<Integer> quantities) {
        if (name.isEmpty() || ingredients.isEmpty() || ingredients.size() != quantities.size()) {
            return null;
        }
        Map<String, Integer> amounts = new LinkedHashMap<>();
        for (int i = 0; i < ingredients.size(); i++) {
            String ingredient = ingredients.get(i);
            int quantity = quantities.get(i);
            if (ingredient.isEmpty() || quantity <= 0 || amounts.containsKey(ingredient)) {
                return null;
            }
            amounts.put(ingredient, quantity);
        }
        return new Recipe(name, amounts);
    }
}
