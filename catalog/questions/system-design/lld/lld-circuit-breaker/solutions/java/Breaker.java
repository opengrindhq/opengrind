import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The state machine: lets calls through, counts their results, and moves between closed, open and half-open. */
class Breaker {
    static final String CLOSED = "closed";
    static final String OPEN = "open";
    static final String HALF_OPEN = "half-open";

    private final long cooldown;
    private final Map<String, Call> inFlight = new HashMap<>();
    private final List<StateListener> listeners = new ArrayList<>();
    private final FailureCheck check = new FailureCheck();
    private final Trials trials = new Trials();
    private TripRule rule;
    private String current = CLOSED;
    private long openedAt = 0;
    private int epoch = 0;

    Breaker(int threshold, long cooldown) {
        this.cooldown = Math.max(0L, cooldown);
        this.rule = new ConsecutiveFailures(threshold);
    }

    void listen(StateListener listener) {
        listeners.add(listener);
    }

    boolean begin(String name, long at) {
        advance(at);
        if (inFlight.containsKey(name) || current.equals(OPEN)) return false;
        if (current.equals(HALF_OPEN) && trials.enough()) moveTo(CLOSED, at); // the count was lowered
        if (current.equals(HALF_OPEN) && !trials.tryStart()) return false;
        inFlight.put(name, new Call(name, at, epoch));
        return true;
    }

    boolean finish(String name, long at, boolean ok) {
        advance(at);
        Call call = inFlight.remove(name);
        if (call == null) return false;
        if (call.epoch != epoch) return true; // began under an earlier state, so its result no longer counts
        boolean failed = check.failed(call, at, ok);
        if (current.equals(HALF_OPEN)) {
            if (failed) {
                moveTo(OPEN, at);
            } else if (trials.succeed()) {
                moveTo(CLOSED, at);
            }
        } else if (rule.record(failed)) {
            moveTo(OPEN, at);
        }
        return true;
    }

    String state(long at) {
        advance(at);
        return current;
    }

    boolean useRule(TripRule rule) {
        if (rule == null) return false;
        this.rule = rule;
        return true;
    }

    void setSlowLimit(long limit) {
        check.slowLimit = limit;
    }

    boolean setTrials(int count) {
        if (count < 1) return false;
        trials.limit = count;
        return true;
    }

    void advance(long at) {
        if (current.equals(OPEN) && at >= openedAt + cooldown) {
            moveTo(HALF_OPEN, openedAt + cooldown);
        }
    }

    private void moveTo(String after, long at) {
        String before = current;
        current = after;
        epoch++;
        rule.reset();
        trials.reset();
        if (after.equals(OPEN)) openedAt = at;
        for (StateListener listener : listeners) {
            listener.changed(at, before, after);
        }
    }
}
