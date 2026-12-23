class Solution {
    public long maxScore(int[] nums1, int[] nums2, int k) {
        int n = nums1.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(nums2[b], nums2[a]));

        PriorityQueue<Integer> heap = new PriorityQueue<>();
        long total = 0;
        long best = 0;
        for (int i : order) {
            long limit = nums2[i];
            int value = nums1[i];
            heap.add(value);
            total += value;
            if (heap.size() > k) {
                // Keep only the k largest nums1 values seen so far.
                int dropped = heap.poll();
                total -= dropped;
            }
            // Every value held has a nums2 value of at least the limit.
            long score = total * limit;
            if (heap.size() == k) {
                best = Math.max(best, score);
            }
        }
        return best;
    }
}
