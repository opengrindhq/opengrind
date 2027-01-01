import java.util.ArrayList;
import java.util.List;

class Solution {
    private int n;
    private long best;
    private List<Integer> group;

    // Add rectangle j to the group: the shared part can only get smaller.
    private void visit(int[][] bottomLeft, int[][] topRight, int j, int left, int bottom, int right, int top) {
        group.add(j);
        left = Math.max(left, bottomLeft[j][0]);
        bottom = Math.max(bottom, bottomLeft[j][1]);
        right = Math.min(right, topRight[j][0]);
        top = Math.min(top, topRight[j][1]);
        int width = right - left;
        int height = top - bottom;
        long side = Math.min(width, height);
        if (group.size() >= 2) {
            long area = side > 0 ? side * side : 0;
            best = Math.max(best, area);
        }
        if (side > 0) {
            for (int k = j + 1; k < n; k++) {
                visit(bottomLeft, topRight, k, left, bottom, right, top);
            }
        }
        group.remove(group.size() - 1);
    }

    public long largestSquareArea(int[][] bottomLeft, int[][] topRight) {
        n = bottomLeft.length;
        best = 0;
        group = new ArrayList<>();
        for (int first = 0; first < n; first++) {
            visit(bottomLeft, topRight, first, bottomLeft[first][0], bottomLeft[first][1], topRight[first][0], topRight[first][1]);
        }
        return best;
    }
}
