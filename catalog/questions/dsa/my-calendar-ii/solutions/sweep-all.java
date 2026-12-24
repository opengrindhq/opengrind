class MyCalendarTwo {
    private final List<int[]> bookings = new ArrayList<>();  // every accepted event

    public MyCalendarTwo() {}

    public boolean book(int startTime, int endTime) {
        // Sweep the start and end moments of every event, the new one included. At the same moment an end
        // sorts before a start, so an event that starts where another ends isn't counted as overlapping it.
        List<int[]> steps = new ArrayList<>();
        steps.add(new int[] {startTime, 1});
        steps.add(new int[] {endTime, -1});
        for (int[] b : bookings) {
            int s = b[0], e = b[1];
            steps.add(new int[] {s, 1});
            steps.add(new int[] {e, -1});
        }
        steps.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int openEvents = 0;
        for (int[] step : steps) {
            int change = step[1];
            openEvents += change;
            if (openEvents >= 3) return false;
        }
        bookings.add(new int[] {startTime, endTime});
        return true;
    }
}
