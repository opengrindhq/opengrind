class Solution {
    public int minMaxLatency(int[] capacities, int[] loads) {
        int n = capacities.length;
        int[] excess = new int[n];
        int[] spare = new int[n];
        for (int i = 0; i < n; i++) {
            excess[i] = Math.max(0, loads[i] - capacities[i]);
            spare[i] = Math.max(0, capacities[i] - loads[i]);
        }
        for (int limit = 0; limit < n; limit++) {
            ArrayDeque<int[]> needs = new ArrayDeque<>();
            ArrayDeque<int[]> room = new ArrayDeque<>();
            boolean stuck = false;
            for (int p = 0; p < n; p++) {
                stuck = !needs.isEmpty() && needs.peekFirst()[0] + limit < p;
                if (stuck) break;
                while (!room.isEmpty() && room.peekFirst()[0] + limit < p) room.pollFirst();
                if (excess[p] > 0) {
                    int left = excess[p];
                    while (left > 0 && !room.isEmpty()) {
                        int[] front = room.peekFirst();
                        int take = Math.min(left, front[1]);
                        front[1] -= take;
                        left -= take;
                        if (front[1] == 0) room.pollFirst();
                    }
                    if (left > 0) needs.addLast(new int[]{p, left});
                }
                if (spare[p] > 0) {
                    int left = spare[p];
                    while (left > 0 && !needs.isEmpty()) {
                        int[] front = needs.peekFirst();
                        int take = Math.min(left, front[1]);
                        front[1] -= take;
                        left -= take;
                        if (front[1] == 0) needs.pollFirst();
                    }
                    if (left > 0) room.addLast(new int[]{p, left});
                }
            }
            if (!stuck && needs.isEmpty()) return limit;
        }
        return -1;
    }
}
