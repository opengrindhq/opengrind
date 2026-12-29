class Solution {
    public int numPrimeArrangements(int n) {
        final long MOD = 1000000007L;
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = i + 1;
        long count = 0;
        do {
            boolean fits = true;
            for (int position = 1; position <= n; position++) {
                int number = order[position - 1];
                if (isPrime(number) && !isPrime(position)) {  // one misplaced prime is enough
                    fits = false;
                    break;
                }
            }
            if (fits) count++;
        } while (nextOrder(order));
        return (int) (count % MOD);
    }

    private boolean isPrime(int x) {
        if (x < 2) return false;
        for (int d = 2; d * d <= x; d++) {
            if (x % d == 0) return false;
        }
        return true;
    }

    // Turns order into the next ordering, smallest first. Returns false after the last one.
    private boolean nextOrder(int[] order) {
        int i = order.length - 2;
        while (i >= 0 && order[i] > order[i + 1]) i--;
        if (i < 0) return false;
        int j = order.length - 1;
        while (order[j] < order[i]) j--;
        swap(order, i, j);
        for (int a = i + 1, b = order.length - 1; a < b; a++, b--) swap(order, a, b);
        return true;
    }

    private void swap(int[] order, int a, int b) {
        int t = order[a];
        order[a] = order[b];
        order[b] = t;
    }
}
