class Solution {
    public int[] smallestRange(int[][] nums) {
        // Each entry is {value, list index, position}; the smallest value is on top.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> a[0] - b[0]);
        int high = nums[0][0];
        for (int i = 0; i < nums.length; i++) {
            heap.offer(new int[] {nums[i][0], i, 0});
            high = Math.max(high, nums[i][0]);
        }
        int bestWidth = Integer.MAX_VALUE, bestLow = 0, bestHigh = 0;
        while (true) {
            int[] top = heap.peek();
            int low = top[0], i = top[1], j = top[2];
            int width = high - low;
            if (width < bestWidth || (width == bestWidth && low < bestLow)) {
                bestWidth = width;
                bestLow = low;
                bestHigh = high;
            }
            if (j + 1 == nums[i].length) break;
            high = Math.max(high, nums[i][j + 1]);
            heap.poll();
            heap.offer(new int[] {nums[i][j + 1], i, j + 1});
        }
        return new int[] {bestLow, bestHigh};
    }
}
