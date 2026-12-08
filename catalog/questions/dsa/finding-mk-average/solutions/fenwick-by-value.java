import java.util.ArrayDeque;

class MKAverage {
    private static final int LIMIT = 100000;  // the largest value a number can take
    private final int m, k;
    private final ArrayDeque<Integer> window = new ArrayDeque<>();
    private long total = 0;
    private final long[] counts = new long[LIMIT + 1];  // Fenwick tree: how many numbers per range
    private final long[] sums = new long[LIMIT + 1];    // Fenwick tree: the sum of those numbers

    public MKAverage(int m, int k) {
        this.m = m;
        this.k = k;
    }

    private void update(int value, long change) {
        for (int i = value; i <= LIMIT; i += i & -i) {
            counts[i] += change;
            sums[i] += change * value;
        }
    }

    private long sumSmallest(long c) {
        int pos = 0;
        long count = 0, sum = 0;
        for (int step = 1 << 16; step > 0; step >>= 1) {
            int nxt = pos + step;
            if (nxt <= LIMIT && count + counts[nxt] < c) {
                pos = nxt;
                count += counts[nxt];
                sum += sums[nxt];
            }
        }
        return sum + (c - count) * (pos + 1);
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
        return (int) ((total - small - large) / (m - 2 * k));
    }
}
