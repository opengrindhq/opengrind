class Solution {
    public int[] smallestRange(int[][] nums) {
        // Each entry is {value, list index, position}; the smallest value is on top.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> a[0] - b[0]);
        int high = nums[0][0];
        for (int i = 0; i < nums.length; i++) {
            heap.offer(new int[] {nums[i][0], i, 0});
            high = Math.max(high, nums[i][0]);
        }
        // {width, low, high} of the narrowest range so far.
        int[] best = null;
        while (true) {
            int[] top = heap.peek();
            int low = top[0], i = top[1], j = top[2];
            int width = high - low;
            if (best == null || width < best[0] || (width == best[0] && low < best[1])) {
                best = new int[] {width, low, high};
            }
            if (j + 1 == nums[i].length) break;
            int nxt = nums[i][j + 1];
            high = Math.max(high, nxt);
            heap.poll();
            heap.offer(new int[] {nxt, i, j + 1});
        }
        return new int[] {best[1], best[2]};
    }
}
