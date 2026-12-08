class Solution {
    public int minTrips(int[][] boxes, int portsCount, int maxBoxes, int maxWeight) {
        int n = boxes.length;
        long[] prefix = new long[n + 1];
        int[] switches = new int[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + boxes[i][1];
        }
        for (int x = 2; x <= n; x++) {
            switches[x] = switches[x - 1] + (boxes[x - 1][0] != boxes[x - 2][0] ? 1 : 0);
        }
        long[] dp = new long[n + 1];
        long[] key = new long[n + 1];
        int[] window = new int[n + 1];
        int head = 0, tail = 0;
        int lo = 0;
        for (int i = 1; i <= n; i++) {
            int j = i - 1;
            key[j] = dp[j] - switches[j + 1];
            while (tail > head && key[window[tail - 1]] >= key[j]) {
                tail--;
            }
            window[tail++] = j;
            while (prefix[i] - prefix[lo] > maxWeight || i - lo > maxBoxes) {
                lo++;
            }
            while (window[head] < lo) {
                head++;
            }
            dp[i] = switches[i] + 2 + key[window[head]];
        }
        return (int) dp[n];
    }
}
