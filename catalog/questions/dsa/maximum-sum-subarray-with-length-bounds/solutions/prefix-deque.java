class Solution {
    public int maxSumWithLengthBounds(int[] profit, int low, int high) {
        int n = profit.length;
        int[] prefix = new int[n + 1];  // prefix[k]: the total of the first k days
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
        int[] dq = new int[n + 1];  // the queue of starts is dq[head..tail - 1]
        int head = 0, tail = 0;
        int best = Integer.MIN_VALUE;
        for (int j = low; j <= n; j++) {
            int i = j - low;
            while (tail > head && prefix[dq[tail - 1]] >= prefix[i]) tail--;  // beaten: start i is newer, and its total is no bigger
            dq[tail++] = i;
            int oldest = j - high;
            while (dq[head] < oldest) head++;  // its run would be too long from now on
            int front = dq[head];
            int length = j - front;  // the run's length, always from low to high
            int total = prefix[j] - prefix[front];
            best = Math.max(best, total);
        }
        return best;
    }
}
