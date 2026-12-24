import java.util.*;

class MyCalendar {
    private final List<int[]> bookings = new ArrayList<>();

    public MyCalendar() {}

    public boolean book(int startTime, int endTime) {
        for (int[] booking : bookings) {
            int s = booking[0], e = booking[1];
            if (s < endTime && startTime < e) return false;
        }
        bookings.add(new int[] {startTime, endTime});
        return true;
    }
}
