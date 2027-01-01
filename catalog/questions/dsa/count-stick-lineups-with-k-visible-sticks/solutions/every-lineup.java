import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countLineups(int n, int k) {
        final long MOD = 1000000007L;
        int[] lineup = new int[n];
        for (int i = 0; i < n; i++) lineup[i] = i + 1;
        long total = 0;
        do {
            int tallest = 0;
            List<Integer> seenAt = new ArrayList<>(); // the places of the sticks that are seen
            for (int place = 0; place < n; place++) {
                int stick = lineup[place];
                if (stick > tallest) {
                    tallest = stick;
                    seenAt.add(place);
                }
            }
            int seen = seenAt.size();
            if (seen == k) total++;
        } while (nextLineup(lineup));
        return (int) (total % MOD);
    }

    // Changes lineup to the next one in dictionary order. Returns false after the last one.
    private boolean nextLineup(int[] lineup) {
        int i = lineup.length - 2;
        while (i >= 0 && lineup[i] > lineup[i + 1]) i--;
        if (i < 0) return false;
        int j = lineup.length - 1;
        while (lineup[j] < lineup[i]) j--;
        swap(lineup, i, j);
        for (int a = i + 1, b = lineup.length - 1; a < b; a++, b--) swap(lineup, a, b);
        return true;
    }

    private void swap(int[] lineup, int a, int b) {
        int stick = lineup[a];
        lineup[a] = lineup[b];
        lineup[b] = stick;
    }
}
