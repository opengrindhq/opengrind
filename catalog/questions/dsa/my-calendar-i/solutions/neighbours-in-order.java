import java.util.*;

class MyCalendar {
    private final TreeMap<Integer, Integer> bookings = new TreeMap<>();  // start -> end; never overlapping

    public MyCalendar() {}

    public boolean book(int startTime, int endTime) {
        Map.Entry<Integer, Integer> before = bookings.floorEntry(startTime);
        if (before != null && before.getValue() > startTime) return false;
        Integer after = bookings.ceilingKey(startTime);
        if (after != null && after < endTime) return false;
        bookings.put(startTime, endTime);
        return true;
    }
}
