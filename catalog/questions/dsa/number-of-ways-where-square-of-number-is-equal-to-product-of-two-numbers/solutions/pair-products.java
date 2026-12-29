class Solution {
    public int numTriplets(int[] nums1, int[] nums2) {
        return countTriplets(nums1, nums2) + countTriplets(nums2, nums1);
    }

    private int countTriplets(int[] squared, int[] pairs) {
        // product -> how many pairs of positions give it
        HashMap<Long, Integer> products = new HashMap<>();
        for (int j = 0; j < pairs.length; j++) {
            for (int k = j + 1; k < pairs.length; k++) {
                long product = (long) pairs[j] * pairs[k];
                products.merge(product, 1, Integer::sum);
            }
        }
        int total = 0;
        for (int x : squared) {
            long square = (long) x * x;
            int ways = products.getOrDefault(square, 0);
            total += ways;
        }
        return total;
    }
}
