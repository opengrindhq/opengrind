import java.util.ArrayList;
import java.util.List;

class Solution {
    public long goodTriplets(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int[] pos1 = new int[n];
        int[] pos2 = new int[n];
        for (int i = 0; i < n; i++) {
            pos1[nums1[i]] = i;
            pos2[nums2[i]] = i;
        }
        long total = 0;
        for (int mid = 0; mid < n; mid++) {
            List<Integer> before = new ArrayList<>(); // values that come before mid in both arrays
            List<Integer> after = new ArrayList<>(); // values that come after mid in both arrays
            for (int v = 0; v < n; v++) {
                if (pos1[v] < pos1[mid] && pos2[v] < pos2[mid]) before.add(v);
                else if (pos1[v] > pos1[mid] && pos2[v] > pos2[mid]) after.add(v);
            }
            long left = before.size();
            long right = after.size();
            total += left * right;
        }
        return total;
    }
}
