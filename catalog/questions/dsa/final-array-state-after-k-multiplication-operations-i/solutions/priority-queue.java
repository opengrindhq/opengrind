class Solution {
    public int[] getFinalState(int[] nums, int k, int multiplier) {
        PriorityQueue<long[]> pq = new PriorityQueue<>((a, b) -> {
            if (a[0] != b[0]) {
                return Long.compare(a[0], b[0]);
            }
            return Long.compare(a[1], b[1]);
        });
        for (int i = 0; i < nums.length; i++) {
            pq.offer(new long[]{nums[i], i});
        }
        for (int step = 0; step < k; step++) {
            long[] top = pq.poll();
            top[0] *= multiplier;
            pq.offer(top);
        }
        int[] res = new int[nums.length];
        while (!pq.isEmpty()) {
            long[] cur = pq.poll();
            res[(int) cur[1]] = (int) cur[0];
        }
        return res;
    }
}
