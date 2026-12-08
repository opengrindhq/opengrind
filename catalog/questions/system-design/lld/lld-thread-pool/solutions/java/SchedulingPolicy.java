import java.util.List;

interface SchedulingPolicy {
    /** The waiting task to run next. The list is not empty and is in submission order. */
    Task pick(List<Task> waiting);
}
