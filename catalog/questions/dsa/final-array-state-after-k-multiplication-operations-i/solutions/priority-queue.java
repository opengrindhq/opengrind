class Solution {
    public int[] getFinalState(int[] nums, int k, int multiplier) {
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> {  // pairs compare by number, then by index
            if (a[0] != b[0]) {
                return Long.compare(a[0], b[0]);
            }
            return Long.compare(a[1], b[1]);
        });
        for (int i = 0; i < nums.length; i++) {
            heap.offer(new long[]{nums[i], i});
        }
        for (int op = 0; op < k; op++) {
            long[] top = heap.poll();
            long val = top[0];
            long idx = top[1];
            long grown = val * multiplier;
            heap.offer(new long[]{grown, idx});
        }
        int[] res = new int[nums.length];
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            res[(int) top[1]] = (int) top[0];
        }
        return res;
    }
}
