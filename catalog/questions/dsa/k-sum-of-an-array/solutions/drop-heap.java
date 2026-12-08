class Solution {
    public long kSum(int[] nums, int k) {
        int n = nums.length;
        long total = 0;
        long[] values = new long[n];
        for (int i = 0; i < n; i++) {
            if (nums[i] > 0) total += nums[i];
            values[i] = Math.abs((long) nums[i]);
        }
        Arrays.sort(values);
        // Each heap entry is {drop, index of the largest value in the drop}; the empty drop comes first.
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        heap.add(new long[]{0, -1});
        long drop = 0;
        for (int step = 0; step < k; step++) {
            long[] top = heap.poll();
            drop = top[0];
            int i = (int) top[1];
            if (i + 1 < n) {
                heap.add(new long[]{drop + values[i + 1], i + 1});
                if (i >= 0) heap.add(new long[]{drop - values[i] + values[i + 1], i + 1});
            }
        }
        return total - drop;
    }
}
