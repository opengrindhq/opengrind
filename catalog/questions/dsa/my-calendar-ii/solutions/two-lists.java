class MyCalendarTwo {
    // Every accepted booking, and the stretches of the calendar already covered twice.
    private final List<int[]> bookings = new ArrayList<>();
    private final List<int[]> doubles = new ArrayList<>();

    public MyCalendarTwo() {}

    public boolean book(int startTime, int endTime) {
        for (int[] d : doubles) {
            int s = d[0], e = d[1];
            if (s < endTime && startTime < e) return false;
        }
        for (int[] b : bookings) {
            int s = b[0], e = b[1];
            int lo = Math.max(s, startTime), hi = Math.min(e, endTime);
            if (lo < hi) doubles.add(new int[] {lo, hi});
        }
        bookings.add(new int[] {startTime, endTime});
        return true;
    }
}
