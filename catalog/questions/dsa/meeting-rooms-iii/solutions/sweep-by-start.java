class Solution {
    public int mostBooked(int n, int[][] meetings) {
        int[][] byStart = meetings.clone();
        Arrays.sort(byStart, (a, b) -> Integer.compare(a[0], b[0]));
        PriorityQueue<Integer> freeRooms = new PriorityQueue<>();
        for (int r = 0; r < n; r++) freeRooms.add(r);
        // (finish time, room) for rooms in use, earliest finish first.
        // Waiting pushes finish times past 32 bits.
        PriorityQueue<long[]> busy = new PriorityQueue<>((a, b) ->
            a[0] != b[0] ? Long.compare(a[0], b[0]) : Long.compare(a[1], b[1]));
        int[] count = new int[n];
        for (int[] m : byStart) {
            int start = m[0], end = m[1];
            while (!busy.isEmpty() && busy.peek()[0] <= start) {
                freeRooms.add((int) busy.poll()[1]);
            }
            int length = end - start;
            long begins;
            int room;
            if (!freeRooms.isEmpty()) {
                begins = start;
                room = freeRooms.poll();
            } else {
                // Every room is busy: the meeting begins when the first one finishes.
                long[] top = busy.poll();
                begins = top[0];
                room = (int) top[1];
            }
            long finish = begins + length;
            busy.add(new long[]{finish, room});
            count[room]++;
        }
        int best = 0;
        for (int r = 1; r < n; r++) {
            if (count[r] > count[best]) best = r;
        }
        return best;
    }
}
