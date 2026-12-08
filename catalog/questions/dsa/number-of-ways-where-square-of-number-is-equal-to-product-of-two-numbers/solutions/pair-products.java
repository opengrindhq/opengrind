class Solution {
    public int numTriplets(int[] nums1, int[] nums2) {
        return countTriplets(nums1, nums2) + countTriplets(nums2, nums1);
    }

    private int countTriplets(int[] squared, int[] pairs) {
        HashMap<Long, Integer> products = new HashMap<>();
        for (int j = 0; j < pairs.length; j++) {
            for (int k = j + 1; k < pairs.length; k++) {
                products.merge((long) pairs[j] * pairs[k], 1, Integer::sum);
            }
        }
        int total = 0;
        for (int x : squared) {
            total += products.getOrDefault((long) x * x, 0);
        }
        return total;
    }
}
