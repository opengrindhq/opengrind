import java.util.ArrayList;
import java.util.List;

class Solution {
    public long numberOfPairs(int[] nums1, int[] nums2, int diff) {
        List<Integer> ordered = new ArrayList<>(); // the gaps of the earlier positions, kept sorted
        long count = 0;
        for (int j = 0; j < nums1.length; j++) {
            int gap = nums1[j] - nums2[j];
            int bound = gap + diff;
            int fits = atMost(ordered, bound); // how many earlier gaps are at most the bound
            count += fits;
            int place = atMost(ordered, gap);
            ordered.add(place, gap);
        }
        return count;
    }

    private int atMost(List<Integer> ordered, int limit) {
        int low = 0;
        int high = ordered.size();
        while (low < high) {
            int mid = (low + high) / 2;
            if (ordered.get(mid) <= limit) low = mid + 1;
            else high = mid;
        }
        return low;
    }
}
