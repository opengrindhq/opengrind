import java.util.Arrays;

class Solution {
    public int[] numMovesStones(int a, int b, int c) {
        int[] v = {a, b, c};
        Arrays.sort(v);
        int x = v[0], y = v[1], z = v[2];

        // Most moves: an outer stone steps in by one spot at a time.
        int low = x, high = z;
        int most = 0;
        int free = high - low - 2;
        while (free > 0) {
            if (high - y > 1) {
                high -= 1;
            } else {
                low += 1;
            }
            free = high - low - 2;
            most += 1;
        }

        // Fewest moves: try every first move. If none ends the game, two moves always can.
        int least = z - x == 2 ? 0 : 2;
        for (int lifted : new int[] {x, z}) {
            for (int lands = x + 1; lands < z; lands++) {
                if (lands == y) continue;
                int left = lifted == x ? y : x;
                int right = lifted == z ? y : z;
                int first = Math.min(left, lands);
                int last = Math.max(right, lands);
                int apart = last - first;
                if (apart == 2) least = 1;
            }
        }
        return new int[] {least, most};
    }
}
