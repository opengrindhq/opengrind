import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public long coloredCells(int n) {
        int[][] sides = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        Set<List<Integer>> blue = new HashSet<>();
        blue.add(List.of(0, 0));
        for (int i = 0; i < n - 1; i++) {
            Set<List<Integer>> newCells = new HashSet<>();
            for (List<Integer> from : blue) {
                int r = from.get(0), c = from.get(1);
                for (int[] side : sides) {
                    List<Integer> cell = List.of(r + side[0], c + side[1]);
                    if (!blue.contains(cell)) newCells.add(cell);
                }
            }
            blue.addAll(newCells);
        }
        return blue.size();
    }
}
