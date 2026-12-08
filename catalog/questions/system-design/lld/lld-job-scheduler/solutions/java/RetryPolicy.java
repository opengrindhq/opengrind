/** How many times a failed run is tried again, and how long after the failure. */
class RetryPolicy {
    final int retries;
    final long delay;

    RetryPolicy(int retries, long delay) {
        this.retries = retries;
        this.delay = delay;
    }

    long nextTry(int failuresSoFar, long now) {
        return failuresSoFar < retries ? now + delay : -1;
    }
}
