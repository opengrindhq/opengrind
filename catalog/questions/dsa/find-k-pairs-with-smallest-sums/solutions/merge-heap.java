class Solution {
    public List<List<Integer>> kSmallestPairs(int[] nums1, int[] nums2, int k) {
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int i = 0; i < nums1.length && i < k; i++) {
            heap.add(new long[]{(long) nums1[i] + nums2[0], i, 0});
        }
        List<List<Integer>> result = new ArrayList<>();
        while (!heap.isEmpty() && result.size() < k) {
            long[] top = heap.poll();
            int i = (int) top[1], j = (int) top[2];
            result.add(Arrays.asList(nums1[i], nums2[j]));
            if (j + 1 < nums2.length) {
                heap.add(new long[]{(long) nums1[i] + nums2[j + 1], i, j + 1});
            }
        }
        return result;
    }
}
