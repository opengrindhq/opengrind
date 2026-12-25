import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public boolean isReachableAtTime(int sx, int sy, int fx, int fy, int t) {
        Set<List<Integer>> cells = new HashSet<>();
        cells.add(List.of(sx, sy));
        for (int second = 0; second < t; second++) {
            Set<List<Integer>> next = new HashSet<>();
            for (List<Integer> cell : cells) {
                for (int stepX = -1; stepX <= 1; stepX++) {
                    for (int stepY = -1; stepY <= 1; stepY++) {
                        if (stepX != 0 || stepY != 0) next.add(List.of(cell.get(0) + stepX, cell.get(1) + stepY));
                    }
                }
            }
            cells = next;
        }
        return cells.contains(List.of(fx, fy));
    }
}
