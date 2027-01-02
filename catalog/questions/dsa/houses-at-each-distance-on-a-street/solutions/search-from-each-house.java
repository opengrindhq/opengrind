import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int[] countPairsByDistance(int n, int x, int y) {
        List<List<Integer>> streets = new ArrayList<>();
        for (int house = 0; house <= n; house++) streets.add(new ArrayList<>());
        for (int house = 1; house < n; house++) {
            streets.get(house).add(house + 1);
            streets.get(house + 1).add(house);
        }
        streets.get(x).add(y);
        streets.get(y).add(x);
        int[] counts = new int[n];
        for (int start = 1; start <= n; start++) {
            int[] steps = new int[n + 1];
            Arrays.fill(steps, -1); // -1 means not reached yet
            steps[start] = 0;
            List<Integer> line = new ArrayList<>();
            line.add(start);
            int i = 0;
            while (i < line.size()) {
                int here = line.get(i);
                i++;
                for (int near : streets.get(here)) {
                    if (steps[near] == -1) {
                        steps[near] = steps[here] + 1;
                        counts[steps[near] - 1]++;
                        line.add(near);
                    }
                }
            }
        }
        return counts;
    }
}
