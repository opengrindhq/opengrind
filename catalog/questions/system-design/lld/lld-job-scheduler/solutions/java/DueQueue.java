import java.util.Comparator;
import java.util.PriorityQueue;

/** The waiting jobs, earliest due time first, and the job scheduled first on a tie. */
class DueQueue {
    private final PriorityQueue<Job> heap =
            new PriorityQueue<>(Comparator.comparingLong((Job j) -> j.due).thenComparingInt(j -> j.seq));

    void push(Job job) {
        heap.add(job);
    }

    Job popDue(long now) {
        Job top = heap.peek();
        if (top == null || top.due > now) return null;
        return heap.poll();
    }

    void remove(Job job) {
        heap.remove(job);
    }
}
