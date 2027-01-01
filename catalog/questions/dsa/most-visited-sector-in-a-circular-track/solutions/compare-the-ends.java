import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] mostVisited(int n, int[] rounds) {
        int start = rounds[0], end = rounds[rounds.length - 1];
        List<Integer> result = new ArrayList<>();
        for (int sector = 1; sector <= n; sector++) {
            // When start is above end, the last lap passes sector n and continues from sector 1.
            boolean busiest = start <= end ? (sector >= start && sector <= end)
                                           : (sector >= start || sector <= end);
            if (busiest) result.add(sector);
        }
        return result.stream().mapToInt(Integer::intValue).toArray();
    }
}
