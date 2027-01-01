class Solution {
    public boolean multiplyOverflows(int a, int b) {
        int low = Integer.MIN_VALUE, top = Integer.MAX_VALUE;
        if (a == 0 || b == 0) return false;
        // Only low times 1 fits. Past here, abs is safe in 32 bits.
        if (a == low || b == low) return a != 1 && b != 1;
        int count = Math.min(Math.abs(a), Math.abs(b)), size = Math.max(Math.abs(a), Math.abs(b));
        int total = 0;
        if ((a < 0) == (b < 0)) {
            for (int copy = 1; copy <= count; copy++) {
                int room = top - total;
                if (size > room) return true;
                total += size;
            }
        } else {
            for (int copy = 1; copy <= count; copy++) {
                int room = low - total;
                if (-size < room) return true;
                total -= size;
            }
        }
        return false;
    }
}
