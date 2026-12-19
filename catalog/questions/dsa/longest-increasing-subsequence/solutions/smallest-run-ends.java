import java.util.ArrayList;
import java.util.List;

class Solution {
    public int lengthOfLis(int[] nums) {
        // ends[k] is the smallest value that can end a rising run of length k + 1.
        List<Integer> ends = new ArrayList<>();
        for (int x : nums) {
            // Binary search for the first end that is not smaller than x.
            int lo = 0, hi = ends.size();
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (ends.get(mid) < x) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            if (lo == ends.size()) {
                ends.add(x);
            } else {
                ends.set(lo, x);
            }
        }
        return ends.size();
    }
}
