class Solution {
    public int longestNondecreasingLength(int[] nums) {
        int n = nums.length;
        long[] prefix = new long[n + 1]; // prefix[i]: the sum of the first i numbers
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int[] blocks = new int[n + 1]; // blocks[i]: the most blocks the first i numbers can form
        long[] last = new long[n + 1]; // last[i]: the smallest last block that goes with it
        long[] ready = new long[n + 1]; // ready[i]: a block may start at cut i once the total reaches this
        // Cuts still worth using, their ready totals rising from front to back.
        int[] queue = new int[n + 1];
        int head = 0;
        int tail = 0;
        queue[tail++] = 0;
        for (int i = 1; i <= n; i++) {
            long total = prefix[i];
            while (tail - head >= 2 && ready[queue[head + 1]] <= total) {
                head++; // a later cut is ready too, now and from here on
            }
            int cut = queue[head];
            blocks[i] = blocks[cut] + 1;
            last[i] = total - prefix[cut];
            ready[i] = total + last[i];
            while (tail > head && ready[queue[tail - 1]] >= ready[i]) {
                tail--; // cut i is later, and ready no later
            }
            queue[tail++] = i;
        }
        return blocks[n];
    }
}
