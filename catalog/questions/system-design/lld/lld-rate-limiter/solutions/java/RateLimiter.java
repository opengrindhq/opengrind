/** The class the tests call. It only passes calls along to the Limiter. */
class RateLimiter {
    private final Limiter limiter;

    public RateLimiter(int limit, long window) {
        limiter = new Limiter(limit, window);
    }

    public boolean allow(String key, long at) {
        return limiter.allow(key, at);
    }

    public int remaining(String key, long at) {
        return limiter.remaining(key, at);
    }

    public void defineTier(String tier, int limit) {
        limiter.defineTier(tier, limit);
    }

    public boolean assignTier(String key, String tier) {
        return limiter.assignTier(key, tier);
    }

    public long retryAfter(String key, long at) {
        return limiter.retryAfter(key, at);
    }

    public boolean setAlgorithm(String name) {
        return limiter.setAlgorithm(name);
    }
}
