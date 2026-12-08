class Window {
    final long start;
    final long end;

    Window(long start, long end) {
        this.start = start;
        this.end = end;
    }

    boolean contains(long now) {
        return start <= now && now < end;
    }
}
