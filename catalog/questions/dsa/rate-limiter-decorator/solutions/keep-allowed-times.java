class RateLimiter {
    private final int maxCalls;
    private final int window;
    private final List<Integer> times = new ArrayList<>();
    private int head = 0;

    RateLimiter(int maxCalls, int window) {
        this.maxCalls = maxCalls;
        this.window = window;
    }

    public boolean allow(int time) {
        while (head < times.size() && times.get(head) <= time - window) head++;
        if (times.size() - head < maxCalls) {
            times.add(time);
            return true;
        }
        return false;
    }
}
