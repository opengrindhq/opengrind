class Solution {
    public List<List<Integer>> kSmallestPairs(int[] nums1, int[] nums2, int k) {
        // {total, i, j}: the largest sum kept sits in front.
        PriorityQueue<long[]> best = new PriorityQueue<>((a, b) -> Long.compare(b[0], a[0]));
        int rows = Math.min(nums1.length, k), columns = Math.min(nums2.length, k);
        for (int i = 0; i < rows; i++) {
            long[] sums = new long[columns];
            for (int j = 0; j < columns; j++) {
                sums[j] = (long) nums1[i] + nums2[j];
            }
            for (int j = 0; j < columns; j++) {
                best.add(new long[]{sums[j], i, j});
                if (best.size() > k) {
                    best.poll();
                }
            }
        }
        List<List<Integer>> result = new ArrayList<>();
        for (long[] entry : best) {
            result.add(Arrays.asList(nums1[(int) entry[1]], nums2[(int) entry[2]]));
        }
        return result;
    }
}
