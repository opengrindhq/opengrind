import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minTowers(int[] arr) {
        // Every tower is kept whole, from its floor cube up to its top.
        List<List<Integer>> towers = new ArrayList<>();
        for (int cube : arr) {
            // best is the tower with the smallest top that is still larger than the cube.
            int best = -1;
            int bestTop = 0;
            for (int i = 0; i < towers.size(); i++) {
                List<Integer> tower = towers.get(i);
                int top = tower.get(tower.size() - 1);
                if (top > cube && (best == -1 || top < bestTop)) {
                    best = i;
                    bestTop = top;
                }
            }
            if (best == -1) {
                // No top is larger, so the cube starts a new tower.
                best = towers.size();
                towers.add(new ArrayList<>());
            }
            towers.get(best).add(cube);
        }
        return towers.size();
    }
}
