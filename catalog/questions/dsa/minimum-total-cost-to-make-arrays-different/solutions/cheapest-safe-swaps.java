import java.util.HashMap;
import java.util.Map;

class Solution {
    public long minimumTotalCost(int[] nums1, int[] nums2) {
        int n = nums1.length;
        // Every matching index has to change, so its index is paid. Count which value the matches hold.
        Map<Integer, Integer> counts = new HashMap<>();
        long total = 0;
        int matches = 0, common = 0, most = 0;
        for (int i = 0; i < n; i++) {
            int value = nums1[i];
            if (value == nums2[i]) {
                total += i;
                matches++;
                int count = counts.merge(value, 1, Integer::sum);
                if (count > most) {
                    common = value;
                    most = count;
                }
            }
        }
        // Each match holding the common value needs a place for it. The other matches are such places.
        int others = matches - most;
        int needed = most - others;
        if (needed <= 0) return total;
        // A helper gives another value away and takes the common one, so neither row may hold it there.
        for (int j = 0; j < n; j++) {
            int value = nums1[j];
            if (value != nums2[j] && value != common && nums2[j] != common) {
                total += j;
                needed--;
                if (needed == 0) return total;
            }
        }
        return -1;
    }
}
