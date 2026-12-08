class Solution {
    public int kEmptySlots(int[] bulbs, int k) {
        int n = bulbs.length;
        int[] day = new int[n];
        for (int d = 1; d <= n; d++) day[bulbs[d - 1] - 1] = d;
        int best = -1;
        ArrayDeque<Integer> window = new ArrayDeque<>();
        for (int j = 0; j < n; j++) {
            while (!window.isEmpty() && day[window.peekLast()] >= day[j]) window.pollLast();
            window.addLast(j);
            while (!window.isEmpty() && window.peekFirst() < j - k + 1) window.pollFirst();
            int a = j - k, b = j + 1;
            if (a >= 0 && b < n) {
                int lo = Math.max(day[a], day[b]);
                int inner = k > 0 ? day[window.peekFirst()] : n + 1;
                if (inner > lo && (best == -1 || lo < best)) best = lo;
            }
        }
        return best;
    }
}
