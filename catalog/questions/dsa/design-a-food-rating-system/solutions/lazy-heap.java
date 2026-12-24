import java.util.Comparator;
import java.util.HashMap;
import java.util.Map;
import java.util.PriorityQueue;

class FoodRatings {
    private static class Entry {
        final int rating;
        final String name;

        Entry(int rating, String name) {
            this.rating = rating;
            this.name = name;
        }
    }

    // The best entry comes first: higher rating, then the smaller name.
    private static final Comparator<Entry> BEST_FIRST = (a, b) ->
        a.rating != b.rating ? Integer.compare(b.rating, a.rating) : a.name.compareTo(b.name);

    private final Map<String, Integer> rating = new HashMap<>();
    private final Map<String, String> cuisineOf = new HashMap<>();
    private final Map<String, PriorityQueue<Entry>> heaps = new HashMap<>();

    public FoodRatings(String[] foods, String[] cuisines, int[] ratings) {
        for (int i = 0; i < foods.length; i++) {
            rating.put(foods[i], ratings[i]);
            cuisineOf.put(foods[i], cuisines[i]);
            heapFor(cuisines[i]).offer(new Entry(ratings[i], foods[i]));
        }
    }

    private PriorityQueue<Entry> heapFor(String cuisine) {
        return heaps.computeIfAbsent(cuisine, c -> new PriorityQueue<>(BEST_FIRST));
    }

    public void changeRating(String food, int newRating) {
        rating.put(food, newRating);
        heapFor(cuisineOf.get(food)).offer(new Entry(newRating, food));
    }

    public String highestRated(String cuisine) {
        PriorityQueue<Entry> heap = heapFor(cuisine);
        Entry top = heap.peek();
        int now = rating.get(top.name);
        // An entry is out of date when its food has a different rating now.
        while (top.rating != now) {
            heap.poll();
            top = heap.peek();
            now = rating.get(top.name);
        }
        return top.name;
    }
}
