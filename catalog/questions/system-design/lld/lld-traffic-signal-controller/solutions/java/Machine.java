import java.util.List;

/** The state machine: which step the junction is in and when that step ends. */
class Machine {
    static final String GREEN = "green";
    static final String YELLOW = "yellow";
    static final String CLEARANCE = "clearance";
    static final String WALK = "walk";

    private final Timing timing;
    private List<Phase> plan;
    private List<Phase> nextPlan = null;
    private int phase = 0;
    private String step = GREEN;
    private long ends;
    private boolean walkWaiting = false;

    Machine(Timing timing, List<Phase> plan) {
        this.timing = timing;
        this.plan = plan;
        this.ends = timing.green;
    }

    private void advance(long now) {
        while (now >= ends) {
            long at = ends;
            if (step.equals(GREEN)) {
                step = YELLOW;
                ends = at + timing.yellow;
            } else if (step.equals(YELLOW)) {
                step = CLEARANCE;
                ends = at + timing.clearance;
            } else if (step.equals(CLEARANCE)) {
                if (nextPlan != null) {
                    plan = nextPlan;
                    nextPlan = null;
                    phase = 0;
                } else {
                    phase = (phase + 1) % plan.size();
                }
                if (walkWaiting) {
                    walkWaiting = false;
                    step = WALK;
                    ends = at + timing.walk;
                } else {
                    step = GREEN;
                    ends = at + timing.green;
                }
            } else {
                step = GREEN;
                ends = at + timing.green;
            }
        }
    }

    String light(String approach, long now) {
        advance(now);
        boolean going = step.equals(GREEN) || step.equals(YELLOW);
        return going && plan.get(phase).includes(approach) ? step : "red";
    }

    String snapshot(long now) {
        StringBuilder out = new StringBuilder();
        for (String approach : Junction.APPROACHES) {
            if (out.length() > 0) {
                out.append(' ');
            }
            out.append(approach).append('=').append(light(approach, now));
        }
        return out.toString();
    }

    boolean walkOn(long now) {
        advance(now);
        return step.equals(WALK);
    }

    boolean requestWalk(long now) {
        advance(now);
        if (walkWaiting) {
            return false;
        }
        walkWaiting = true;
        return true;
    }

    void changePlan(List<Phase> newPlan, long now) {
        advance(now);
        nextPlan = newPlan;
    }
}
