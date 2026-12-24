import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class FoodRatings {
    private final Map<String, Integer> rating = new HashMap<>();
    private final Map<String, List<String>> foodsIn = new HashMap<>();

    public FoodRatings(String[] foods, String[] cuisines, int[] ratings) {
        for (int i = 0; i < foods.length; i++) {
            rating.put(foods[i], ratings[i]);
            foodsIn.computeIfAbsent(cuisines[i], c -> new ArrayList<>()).add(foods[i]);
        }
    }

    public void changeRating(String food, int newRating) {
        rating.put(food, newRating);
    }

    public String highestRated(String cuisine) {
        String best = null;
        for (String food : foodsIn.get(cuisine)) {
            if (best == null) {
                best = food;
                continue;
            }
            int r = rating.get(food), b = rating.get(best);
            if (r > b || (r == b && food.compareTo(best) < 0)) best = food;
        }
        return best;
    }
}
