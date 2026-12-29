class Solution {
    public long minTransportCost(int[] weights, int[] categories) {
        int n = weights.length;
        int zeroCount = 0;
        for (int c : categories) {
            if (c == 0) zeroCount++;
        }
        int oneCount = n - zeroCount;
        if (zeroCount != oneCount) return -1;
        int[] zeros = new int[zeroCount];
        int[] ones = new int[oneCount];
        int z = 0, o = 0;
        for (int i = 0; i < n; i++) {
            if (categories[i] == 0) zeros[z++] = weights[i];
            else ones[o++] = weights[i];
        }
        Arrays.sort(zeros);
        Arrays.sort(ones);
        long total = 0;
        // The heaviest item left always sets a cost, so give it the heaviest partner left.
        for (int i = zeroCount - 1; i >= 0; i--) {
            int a = zeros[i], b = ones[i];
            int cost = Math.max(a, b);
            total += cost;
        }
        return total;
    }
}
