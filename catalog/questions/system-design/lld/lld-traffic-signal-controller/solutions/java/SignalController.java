import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class SignalController {
    private final Junction junction = new Junction();
    private final Machine machine;

    public SignalController(int green, int yellow, int clearance) {
        machine = new Machine(new Timing(green, yellow, clearance), junction.defaultPlan());
    }

    public String light(String approach, long now) {
        return junction.knows(approach) ? machine.light(approach, now) : "";
    }

    public String snapshot(long now) {
        return machine.snapshot(now);
    }

    public boolean pressWalk(long now) {
        return machine.requestWalk(now);
    }

    public String walkSignal(long now) {
        return machine.walkOn(now) ? "walk" : "wait";
    }

    public boolean setPlan(List<String> plan, long now) {
        List<Phase> phases = junction.buildPlan(plan);
        if (phases == null) {
            return false;
        }
        machine.changePlan(phases, now);
        return true;
    }
}
