import java.util.ArrayList;
import java.util.List;

class Solution {
    private static final int MOD = 1000000007;
    private int n, k;
    private List<int[]> segments; // the segments drawn so far, left to right
    private int count;

    public int countSegmentSets(int n, int k) {
        this.n = n;
        this.k = k;
        segments = new ArrayList<>();
        count = 0;
        draw(0);
        return count;
    }

    // free is the first point the next segment may start at.
    private void draw(int free) {
        if (segments.size() == k) {
            int number = count + 1; // which set this is
            count = number % MOD;
            return;
        }
        for (int start = free; start < n - 1; start++) {
            for (int end = start + 1; end < n; end++) {
                segments.add(new int[] {start, end});
                draw(end); // the next one may touch this one at its end
                segments.remove(segments.size() - 1);
            }
        }
    }
}
