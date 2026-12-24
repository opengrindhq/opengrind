import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxUncrossedLines(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int best = 0;
        // Each bit of mask says whether that top number is picked.
        for (long mask = 0; mask < (1L << n); mask++) {
            List<Integer> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    picked.add(nums1[i]);
                }
            }
            // Only a longer choice can beat best, so a shorter one is not checked.
            if (picked.size() <= best) {
                continue;
            }
            // Walk the bottom row once, joining the picked numbers in order.
            int joined = 0;
            for (int y : nums2) {
                if (joined < picked.size() && picked.get(joined) == y) {
                    joined++;
                }
            }
            if (joined == picked.size()) {
                best = joined;
            }
        }
        return best;
    }
}
