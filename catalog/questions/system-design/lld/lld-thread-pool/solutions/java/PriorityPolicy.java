import java.util.List;

/** The highest priority goes first, and the earliest submitted among equals. */
class PriorityPolicy implements SchedulingPolicy {
    @Override
    public Task pick(List<Task> waiting) {
        Task best = waiting.get(0);
        for (Task task : waiting) {
            if (task.priority > best.priority) {
                best = task;
            }
        }
        return best;
    }
}
