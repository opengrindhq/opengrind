/** The minutes of each day when a user must not be interrupted. */
class QuietHours {
    static final int DAY = 1440;

    final int start;
    final int end;

    QuietHours(int start, int end) {
        this.start = start;
        this.end = end;
    }

    boolean covers(long at) {
        int minute = (int) (at % DAY);
        if (start < end) {
            return start <= minute && minute < end;
        }
        if (start > end) {
            return minute >= start || minute < end;
        }
        return false;
    }
}
