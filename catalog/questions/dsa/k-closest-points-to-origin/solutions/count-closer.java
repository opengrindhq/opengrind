import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public List<List<Integer>> kClosest(int[][] points, int k) {
        List<List<Integer>> keep = new ArrayList<>();
        for (int i = 0; i < points.length; i++) {
            int xi = points[i][0], yi = points[i][1];
            int di = xi * xi + yi * yi;
            int nearer = 0;
            for (int j = 0; j < points.length; j++) {
                int xj = points[j][0], yj = points[j][1];
                int dj = xj * xj + yj * yj;
                // A tie counts as nearer only when the other point comes earlier in the list.
                if (dj < di || (dj == di && j < i)) {
                    nearer++;
                }
            }
            if (nearer < k) {
                keep.add(Arrays.asList(xi, yi));
            }
        }
        return keep;
    }
}
