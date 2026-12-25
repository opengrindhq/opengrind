import java.util.*;

class Solution {
    private int n, goal, k;
    private long count = 0;

    public int numMusicPlaylists(int n, int goal, int k) {
        this.n = n;
        this.goal = goal;
        this.k = k;
        extend(new ArrayList<>());
        return (int) (count % 1_000_000_007L);
    }

    private void extend(List<Integer> history) {
        if (history.size() == goal) {
            int used = new HashSet<>(history).size();
            if (used == n) count++;
            return;
        }
        for (int song = 1; song <= n; song++) {
            int last = history.lastIndexOf(song);
            if (last >= 0) {
                int others = new HashSet<>(history.subList(last + 1, history.size())).size();
                if (others < k) continue;
            }
            List<Integer> longer = new ArrayList<>(history);
            longer.add(song);
            extend(longer);
        }
    }
}
