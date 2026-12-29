class Solution {
    public int minOperations(int[] values) {
        int g = 0;
        for (int v : values) g = gcd(g, v);
        if (g > 1) return 0;
        int n = values.length;
        long[] work = new long[n];
        for (int i = 0; i < n; i++) work[i] = values[i];
        int operations = 0;
        for (int i = 0; i < n; i++) {
            while (work[i] % 2 != 0) {
                int left = Math.min(i, n - 2);  // the last value has no right neighbour
                long a = work[left], b = work[left + 1];
                long difference = a - b, total = a + b;
                work[left] = difference;
                work[left + 1] = total;
                operations++;
            }
        }
        return operations;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
