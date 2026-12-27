import java.util.ArrayDeque;
import java.util.Arrays;

class MKAverage {
    private final int m, k;
    private final ArrayDeque<Integer> window = new ArrayDeque<>();

    public MKAverage(int m, int k) {
        this.m = m;
        this.k = k;
    }

    public void addElement(int num) {
        window.addLast(num);
        if (window.size() > m) window.pollFirst();
    }

    public int calculateMKAverage() {
        if (window.size() < m) return -1;
        int[] ordered = new int[m];
        int i = 0;
        for (int num : window) ordered[i++] = num;
        Arrays.sort(ordered);
        int[] kept = Arrays.copyOfRange(ordered, k, m - k);
        long middle = 0;
        for (int num : kept) middle += num;
        return (int) (middle / kept.length);
    }
}
