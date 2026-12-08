/** Holds when the minute of the day is in a window that may wrap past midnight. */
class DuringHours implements Condition {
    private final int start;
    private final int end;

    DuringHours(int start, int end) {
        this.start = start;
        this.end = end;
    }

    public boolean holds(Request request) {
        long minute = request.at % 1440;
        if (start <= end) {
            return minute >= start && minute < end;
        }
        return minute >= start || minute < end;
    }
}
