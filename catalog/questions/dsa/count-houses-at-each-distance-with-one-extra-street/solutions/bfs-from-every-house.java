import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public long[] countPairsByDistance(int n, int x, int y) {
        List<List<Integer>> streets = new ArrayList<>();
        for (int house = 0; house <= n; house++) streets.add(new ArrayList<>());
        for (int house = 1; house < n; house++) {
            streets.get(house).add(house + 1);
            streets.get(house + 1).add(house);
        }
        streets.get(x).add(y);
        streets.get(y).add(x);
        long[] counts = new long[n];
        for (int start = 1; start <= n; start++) {
            int[] dist = new int[n + 1];
            Arrays.fill(dist, -1);
            dist[start] = 0;
            int[] queue = new int[n];
            queue[0] = start;
            int size = 1;
            for (int i = 0; i < size; i++) {
                int house = queue[i];
                for (int other : streets.get(house)) {
                    if (dist[other] < 0) {
                        dist[other] = dist[house] + 1;
                        counts[dist[other] - 1]++;
                        queue[size++] = other;
                    }
                }
            }
        }
        return counts;
    }
}
