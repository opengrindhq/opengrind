import java.util.ArrayList;
import java.util.List;

class MyCalendarThree {
    private final List<int[]> bookings = new ArrayList<>();

    public int book(int startTime, int endTime) {
        bookings.add(new int[] {startTime, endTime});
        int best = 0;
        for (int[] booking : bookings) {
            int p = booking[0];
            int covering = 0;
            for (int[] other : bookings) {
                int s = other[0], e = other[1];
                if (s <= p && p < e) covering++;
            }
            best = Math.max(best, covering);
        }
        return best;
    }
}
