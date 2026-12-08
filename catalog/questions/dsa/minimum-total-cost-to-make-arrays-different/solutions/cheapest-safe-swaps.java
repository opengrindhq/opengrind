import java.util.HashMap;
import java.util.Map;

class Solution {
    public long minimumTotalCost(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int matchCount = 0;
        for (int i = 0; i < n; i++) {
            if (nums1[i] == nums2[i]) matchCount++;
        }
        if (matchCount == 0) return 0;
        Map<Integer, Integer> counts = new HashMap<>();
        long total = 0;
        for (int i = 0; i < n; i++) {
            if (nums1[i] == nums2[i]) {
                counts.merge(nums1[i], 1, Integer::sum);
                total += i;
            }
        }
        int common = -1, most = 0;
        for (Map.Entry<Integer, Integer> kv : counts.entrySet()) {
            if (kv.getValue() > most) {
                most = kv.getValue();
                common = kv.getKey();
            }
        }
        long needed = 2L * most - matchCount;
        if (needed <= 0) return total;
        for (int j = 0; j < n; j++) {
            if (nums1[j] != nums2[j] && nums1[j] != common && nums2[j] != common) {
                total += j;
                needed--;
                if (needed == 0) return total;
            }
        }
        return -1;
    }
}
