class Solution {
    public List<List<Integer>> kSmallestPairs(int[] nums1, int[] nums2, int k) {
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        // Each row i pairs nums1[i] with nums2 in order. Only the front of each row competes.
        long[] firsts = new long[Math.min(nums1.length, k)];
        for (int i = 0; i < firsts.length; i++) {
            firsts[i] = (long) nums1[i] + nums2[0];
            heap.add(new long[]{firsts[i], i, 0});
        }
        List<List<Integer>> result = new ArrayList<>();
        while (!heap.isEmpty() && result.size() < k) {
            long[] top = heap.poll();
            int i = (int) top[1], j = (int) top[2];
            result.add(Arrays.asList(nums1[i], nums2[j]));
            if (j + 1 < nums2.length) {
                long following = (long) nums1[i] + nums2[j + 1];
                heap.add(new long[]{following, i, j + 1});
            }
        }
        return result;
    }
}
