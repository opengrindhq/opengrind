class MyCalendarTwo {
    // Every accepted booking, and the stretches of the calendar already covered twice.
    private final List<int[]> bookings = new ArrayList<>();
    private final List<int[]> doubles = new ArrayList<>();

    public MyCalendarTwo() {}

    public boolean book(int startTime, int endTime) {
        for (int[] d : doubles) {
            if (d[0] < endTime && startTime < d[1]) return false;
        }
        for (int[] b : bookings) {
            int lo = Math.max(b[0], startTime), hi = Math.min(b[1], endTime);
            if (lo < hi) doubles.add(new int[] {lo, hi});
        }
        bookings.add(new int[] {startTime, endTime});
        return true;
    }
}
