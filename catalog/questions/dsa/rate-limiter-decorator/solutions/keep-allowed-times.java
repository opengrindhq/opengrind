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
        int cutoff = time - window;
        while (head < times.size() && times.get(head) <= cutoff) head++;
        int inWindow = times.size() - head;
        if (inWindow < maxCalls) {
            times.add(time);
            return true;
        }
        return false;
    }
}
