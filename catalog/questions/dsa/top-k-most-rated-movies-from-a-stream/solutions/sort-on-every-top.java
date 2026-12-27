import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class TopMovies {
    private final int k;
    private final Map<String, Integer> counts = new HashMap<>(); // movie -> its number of ratings

    TopMovies(int k) {
        this.k = k;
    }

    public void rate(String movie) {
        counts.merge(movie, 1, Integer::sum);
    }

    public List<String> top() {
        List<String> ranked = new ArrayList<>(counts.keySet());
        // Highest count first, then the smaller name.
        ranked.sort((a, b) -> {
            int countA = counts.get(a), countB = counts.get(b);
            return countA != countB ? Integer.compare(countB, countA) : a.compareTo(b);
        });
        return new ArrayList<>(ranked.subList(0, Math.min(k, ranked.size())));
    }
}
