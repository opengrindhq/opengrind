class Slot {
    final int day;
    final int start;
    final int end;

    Slot(int day, int start, int end) {
        this.day = day;
        this.start = start;
        this.end = end;
    }

    boolean clashes(Slot other) {
        return day == other.day && start < other.end && other.start < end;
    }
}
