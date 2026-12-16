class Solution {
    public int minRooms(int[][] intervals) {
        int[][] meetings = intervals.clone();
        Arrays.sort(meetings, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        List<Integer> roomEnds = new ArrayList<>(); // for each room, the time it is next free
        for (int[] meeting : meetings) {
            int start = meeting[0], end = meeting[1];
            boolean placed = false;
            for (int r = 0; r < roomEnds.size(); r++) {
                int freeAt = roomEnds.get(r);
                if (freeAt <= start) {
                    roomEnds.set(r, end);
                    placed = true;
                    break;
                }
            }
            if (!placed) {
                roomEnds.add(end); // every room is busy: open a new one
            }
        }
        return roomEnds.size();
    }
}
