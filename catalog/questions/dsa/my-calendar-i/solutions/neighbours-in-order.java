import java.util.*;

class MyCalendar {
    private final TreeMap<Integer, Integer> bookings = new TreeMap<>();  // start -> end; they never overlap

    public MyCalendar() {}

    public boolean book(int startTime, int endTime) {
        Map.Entry<Integer, Integer> before = bookings.floorEntry(startTime);
        if (before != null) {
            int beforeEnd = before.getValue();
            if (beforeEnd > startTime) return false;
        }
        Map.Entry<Integer, Integer> after = bookings.ceilingEntry(startTime);
        if (after != null) {
            int afterStart = after.getKey();
            if (afterStart < endTime) return false;
        }
        bookings.put(startTime, endTime);
        return true;
    }
}
