class Solution {
    public int kEmptySlots(int[] bulbs, int k) {
        int n = bulbs.length;
        int[] day = new int[n + 1];  // day[p]: the day lamp p lights; place 0 is unused
        for (int d = 1; d <= n; d++) day[bulbs[d - 1]] = d;
        int best = -1;
        ArrayDeque<Integer> waiting = new ArrayDeque<>();  // lamps between the ends, their days rising from front to back
        for (int lamp = 1; lamp < n; lamp++) {  // the last one between; the right end is next to it
            int left = lamp - k, right = lamp + 1;
            while (!waiting.isEmpty() && day[waiting.peekLast()] > day[lamp]) waiting.pollLast();
            waiting.addLast(lamp);
            while (!waiting.isEmpty() && waiting.peekFirst() <= left) waiting.pollFirst();
            if (left >= 1) {
                int earliest = k > 0 ? day[waiting.peekFirst()] : n + 1;
                int later = Math.max(day[left], day[right]);
                if (earliest > later && (best == -1 || later < best)) best = later;
            }
        }
        return best;
    }
}
