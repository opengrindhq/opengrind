import java.util.List;

/** The task that has waited longest goes first. */
class FifoPolicy implements SchedulingPolicy {
    @Override
    public Task pick(List<Task> waiting) {
        return waiting.get(0);
    }
}
