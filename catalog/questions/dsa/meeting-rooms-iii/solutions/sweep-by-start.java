class Solution {
    public int mostBooked(int n, int[][] meetings) {
        int[][] sorted = meetings.clone();
        Arrays.sort(sorted, (a, b) -> Integer.compare(a[0], b[0]));
        PriorityQueue<Integer> freeRooms = new PriorityQueue<>();
        for (int r = 0; r < n; r++) freeRooms.add(r);
        // (finish time, room) for rooms in use, earliest finish first.
        PriorityQueue<int[]> busy = new PriorityQueue<>((a, b) ->
            a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int[] count = new int[n];
        for (int[] m : sorted) {
            int start = m[0], end = m[1];
            while (!busy.isEmpty() && busy.peek()[0] <= start) {
                freeRooms.add(busy.poll()[1]);
            }
            int room;
            if (!freeRooms.isEmpty()) {
                room = freeRooms.poll();
                busy.add(new int[]{end, room});
            } else {
                int[] top = busy.poll();
                room = top[1];
                busy.add(new int[]{top[0] + end - start, room});
            }
            count[room]++;
        }
        int best = 0;
        for (int r = 1; r < n; r++) {
            if (count[r] > count[best]) best = r;
        }
        return best;
    }
}
