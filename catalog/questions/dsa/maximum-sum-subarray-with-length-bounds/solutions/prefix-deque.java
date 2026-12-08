class Solution {
    public int maxSumWithLengthBounds(int[] profit, int low, int high) {
        int n = profit.length;
        int[] prefix = new int[n + 1];
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
        int[] dq = new int[n + 1];
        int head = 0, tail = 0;
        int best = Integer.MIN_VALUE;
        for (int j = low; j <= n; j++) {
            int i = j - low;
            while (tail > head && prefix[dq[tail - 1]] >= prefix[i]) tail--;
            dq[tail++] = i;
            while (dq[head] < j - high) head++;
            best = Math.max(best, prefix[j] - prefix[dq[head]]);
        }
        return best;
    }
}
