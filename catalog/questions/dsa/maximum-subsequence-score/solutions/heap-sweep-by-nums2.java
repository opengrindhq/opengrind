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
            heap.add(nums1[i]);
            total += nums1[i];
            if (heap.size() > k) {
                // Keep only the k largest nums1 values seen so far.
                total -= heap.poll();
            }
            if (heap.size() == k) {
                // nums2[i] is the smallest nums2 value in play, so it limits the score.
                best = Math.max(best, total * nums2[i]);
            }
        }
        return best;
    }
}
