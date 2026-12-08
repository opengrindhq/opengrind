import java.util.ArrayList;
import java.util.List;

/** The shared line of waiting tasks, kept in the order they were submitted. */
class TaskQueue {
    private final List<Task> waiting = new ArrayList<>();

    void add(Task task) {
        waiting.add(task);
    }

    /** Removes and returns the task the policy picks, or null if nothing waits. */
    Task take(SchedulingPolicy policy) {
        if (waiting.isEmpty()) {
            return null;
        }
        Task task = policy.pick(waiting);
        waiting.remove(task);
        return task;
    }

    List<Task> drain() {
        List<Task> all = new ArrayList<>(waiting);
        waiting.clear();
        return all;
    }

    int size() {
        return waiting.size();
    }
}
