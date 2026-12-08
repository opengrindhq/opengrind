class Solution {
    public int longestNondecreasingLength(int[] nums) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int[] pieces = new int[n + 1];
        long[] last = new long[n + 1];
        int[] queue = new int[n + 1];
        int head = 0;
        int tail = 0;
        queue[tail++] = 0;
        for (int i = 1; i <= n; i++) {
            while (tail - head >= 2 && prefix[queue[head + 1]] + last[queue[head + 1]] <= prefix[i]) {
                head++;
            }
            int j = queue[head];
            pieces[i] = pieces[j] + 1;
            last[i] = prefix[i] - prefix[j];
            long key = prefix[i] + last[i];
            while (tail > head && prefix[queue[tail - 1]] + last[queue[tail - 1]] >= key) {
                tail--;
            }
            queue[tail++] = i;
        }
        return pieces[n];
    }
}
