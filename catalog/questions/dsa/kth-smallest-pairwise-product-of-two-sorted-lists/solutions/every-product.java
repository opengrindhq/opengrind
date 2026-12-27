import java.util.*;

class Solution {
    public long kthSmallestProduct(int[] nums1, int[] nums2, long k) {
        List<Long> products = new ArrayList<>();
        for (int x : nums1) {
            for (int y : nums2) {
                products.add((long) x * y);  // 64 bits: a product can reach 10^10
            }
        }
        List<Long> inOrder = new ArrayList<>(products);
        Collections.sort(inOrder);
        int position = (int) (k - 1);  // places are counted from 1, positions from 0
        return inOrder.get(position);
    }
}
