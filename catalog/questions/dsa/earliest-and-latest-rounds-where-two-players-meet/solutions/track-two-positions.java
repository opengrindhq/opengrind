import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

class Solution {
    private final Map<List<Integer>, int[]> memo = new HashMap<>();

    public int[] earliestAndLatest(int n, int firstPlayer, int secondPlayer) {
        return solve(n, firstPlayer, secondPlayer);
    }

    private static Set<List<Integer>> nextPlaces(int size, int first, int second) {
        Set<List<Integer>> places = new HashSet<>();
        places.add(List.of(1, 2)); // where our two would stand if nobody else went on
        for (int i = 1; i <= (size + 1) / 2; i++) {
            int j = size + 1 - i; // the opponent of i; the middle place is its own
            // Ours wins, and nobody else goes on.
            if (i == first || i == second || j == first || j == second) continue;
            Set<List<Integer>> pushed = new HashSet<>();
            for (List<Integer> place : places) {
                for (int p : new int[]{i, j}) {
                    // The winner p pushes back each of ours that stands behind it.
                    int dx = p < first ? 1 : 0, dy = p < second ? 1 : 0;
                    pushed.add(List.of(place.get(0) + dx, place.get(1) + dy));
                }
            }
            places = pushed;
        }
        return places;
    }

    // Rounds until our two meet, as {earliest, latest}, from a row of this size.
    private int[] solve(int size, int first, int second) {
        if (first + second == size + 1) return new int[]{1, 1};
        List<Integer> key = List.of(size, first, second);
        if (memo.containsKey(key)) return memo.get(key);
        int half = (size + 1) / 2;
        int early = size, late = 0;
        for (List<Integer> place : nextPlaces(size, first, second)) {
            int[] sub = solve(half, place.get(0), place.get(1));
            early = Math.min(early, sub[0]);
            late = Math.max(late, sub[1]);
        }
        int[] result = {early + 1, late + 1};
        memo.put(key, result);
        return result;
    }
}
