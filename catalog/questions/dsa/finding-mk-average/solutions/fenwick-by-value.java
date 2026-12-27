import java.util.ArrayDeque;

class MKAverage {
    private static final int LIMIT = 100000;  // the largest value a number can take
    private final int m, k;
    private final ArrayDeque<Integer> window = new ArrayDeque<>();
    private long total = 0;
    private final long[] counts = new long[LIMIT + 1];  // Fenwick tree: how many of the window's numbers each block holds
    private final long[] sums = new long[LIMIT + 1];    // Fenwick tree: what those numbers add up to

    public MKAverage(int m, int k) {
        this.m = m;
        this.k = k;
    }

    private void update(int value, long change) {
        long worth = change * value;
        for (int i = value; i <= LIMIT; i += i & -i) {
            counts[i] += change;
            sums[i] += worth;
        }
    }

    private long sumSmallest(long c) {
        // Take every block that keeps the count below c. The next value fills the places left.
        int pos = 0;
        long count = 0, taken = 0;
        for (int step = 1 << 16; step > 0; step >>= 1) {
            int nxt = pos + step;
            if (nxt <= LIMIT && count + counts[nxt] < c) {
                count += counts[nxt];
                taken += sums[nxt];
                pos = nxt;
            }
        }
        int value = pos + 1;
        long rest = (c - count) * value;
        long smallest = taken + rest;
        return smallest;
    }

    public void addElement(int num) {
        window.addLast(num);
        total += num;
        update(num, 1);
        if (window.size() > m) {
            int old = window.pollFirst();
            total -= old;
            update(old, -1);
        }
    }

    public int calculateMKAverage() {
        if (window.size() < m) return -1;
        long small = sumSmallest(k);
        long large = total - sumSmallest(m - k);
        long middle = total - small - large;
        int kept = m - 2 * k;
        return (int) (middle / kept);
    }
}
