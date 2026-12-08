import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the workers, the shared queue and the tasks, and settles whatever has ended up to a given time. */
class Pool {
    private final List<Worker> workers = new ArrayList<>();
    private final TaskQueue queue = new TaskQueue();
    private final Map<String, Task> tasks = new LinkedHashMap<>();
    private final List<String> finished = new ArrayList<>();
    private final List<String> failed = new ArrayList<>();
    private final SchedulingPolicy fifoPolicy = new FifoPolicy();
    private final SchedulingPolicy priorityPolicy = new PriorityPolicy();
    private SchedulingPolicy policy = fifoPolicy;
    private boolean stopped = false;

    Pool(int count) {
        for (int i = 1; i <= Math.max(1, count); i++) {
            workers.add(new Worker("W-" + i));
        }
    }

    Task submit(String name, int cost, int priority, boolean fails, long at) {
        advance(at);
        if (stopped || name.isEmpty() || cost < 1) {
            return null;
        }
        Task task = new Task("T-" + (tasks.size() + 1), name, cost, priority, fails);
        tasks.put(task.id, task);
        queue.add(task);
        dispatch(at);
        return task;
    }

    /** Ends tasks one at a time, earliest end first and lowest worker first, and refills each worker as it frees. */
    void advance(long now) {
        while (true) {
            Worker next = null;
            for (Worker worker : workers) {
                Task current = worker.current;
                if (current != null && current.finishAt <= now
                        && (next == null || current.finishAt < next.current.finishAt)) {
                    next = worker;
                }
            }
            if (next == null) {
                return;
            }
            Task task = next.current;
            next.current = null;
            task.status = task.fails ? "failed" : "done";
            finished.add(task.id);
            if (task.fails) {
                failed.add(task.id);
            }
            dispatch(task.finishAt);
        }
    }

    private void dispatch(long at) {
        for (Worker worker : workers) {
            if (worker.current != null) {
                continue;
            }
            Task task = queue.take(policy);
            if (task == null) {
                return;
            }
            task.status = "running";
            task.worker = worker.name;
            task.finishAt = at + task.cost;
            worker.current = task;
        }
    }

    String statusOf(String id) {
        Task task = tasks.get(id);
        return task == null ? "" : task.status;
    }

    String workerOf(String id) {
        Task task = tasks.get(id);
        return task == null ? "" : task.worker;
    }

    List<String> finishedIds() {
        return new ArrayList<>(finished);
    }

    List<String> failedIds() {
        return new ArrayList<>(failed);
    }

    int idleCount() {
        int idle = 0;
        for (Worker worker : workers) {
            if (worker.current == null) {
                idle++;
            }
        }
        return idle;
    }

    int queueSize() {
        return queue.size();
    }

    boolean shutdown(long at) {
        advance(at);
        if (stopped) {
            return false;
        }
        stopped = true;
        return true;
    }

    int shutdownNow(long at) {
        advance(at);
        stopped = true;
        List<Task> dropped = queue.drain();
        for (Task task : dropped) {
            task.status = "dropped";
        }
        return dropped.size();
    }

    boolean terminated() {
        return stopped && queue.size() == 0 && idleCount() == workers.size();
    }

    boolean setPolicy(String name) {
        if ("fifo".equals(name)) {
            policy = fifoPolicy;
            return true;
        }
        if ("priority".equals(name)) {
            policy = priorityPolicy;
            return true;
        }
        return false;
    }
}
