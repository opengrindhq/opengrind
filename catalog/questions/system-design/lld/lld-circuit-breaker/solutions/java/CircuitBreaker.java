import java.util.List;

/** The class the tests call. It only passes calls along to the breaker. */
class CircuitBreaker {
    private final Breaker breaker;
    private final TransitionLog log = new TransitionLog();

    public CircuitBreaker(int threshold, long cooldown) {
        breaker = new Breaker(threshold, cooldown);
        breaker.listen(log);
    }

    public boolean begin(String call, long at) {
        return breaker.begin(call, at);
    }

    public boolean finish(String call, long at, boolean ok) {
        return breaker.finish(call, at, ok);
    }

    public String state(long at) {
        return breaker.state(at);
    }

    public List<String> transitions(long at) {
        breaker.advance(at);
        return log.snapshot();
    }

    public void setSlow(long limit) {
        breaker.setSlowLimit(limit);
    }

    public boolean useRate(int window, int percent) {
        return breaker.useRule(FailureRate.of(window, percent));
    }

    public boolean setTrials(int count) {
        return breaker.setTrials(count);
    }
}
