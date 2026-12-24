import java.util.ArrayList;
import java.util.List;

class MyCalendarThree {
    // Each change is {time, change}: a start is +1 and an end is -1, so an end sorts first at a tie.
    private final List<int[]> changes = new ArrayList<>();

    public int book(int startTime, int endTime) {
        changes.add(new int[] {startTime, 1});
        changes.add(new int[] {endTime, -1});
        changes.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int running = 0, best = 0;
        for (int[] c : changes) {
            int time = c[0], change = c[1];
            running += change;
            best = Math.max(best, running);
        }
        return best;
    }
}
