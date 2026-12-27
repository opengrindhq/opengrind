class Solution {
    public long kSum(int[] nums, int k) {
        int n = nums.length;
        long total = 0;
        long[] values = new long[n];
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            if (x > 0) total += x;
            long cost = Math.abs((long) x);  // what the largest sum loses if we change our mind about x
            values[i] = cost;
        }
        Arrays.sort(values);
        // Each heap entry is {drop, index of the largest value in the drop}; the empty drop comes first.
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        heap.add(new long[]{0, -1});
        long answer = total;
        for (int step = 0; step < k; step++) {
            long[] top = heap.poll();
            long drop = top[0];
            int i = (int) top[1];
            answer = total - drop;
            if (i + 1 < n) {
                long value = values[i + 1];
                long added = drop + value;
                heap.add(new long[]{added, i + 1});
                if (i >= 0) {
                    long swapped = drop - values[i] + value;
                    heap.add(new long[]{swapped, i + 1});
                }
            }
        }
        return answer;
    }
}
