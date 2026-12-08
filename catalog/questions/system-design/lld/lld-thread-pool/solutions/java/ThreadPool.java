import java.util.List;

/** The class the tests call. It passes calls to the pool and turns "nothing" into each method's answer. */
class ThreadPool {
    private final Pool pool;

    public ThreadPool(int workers) {
        pool = new Pool(workers);
    }

    public String submit(String name, int cost, long at) {
        return idOf(pool.submit(name, cost, 0, false, at));
    }

    public void advance(long now) {
        pool.advance(now);
    }

    public String status(String task) {
        return pool.statusOf(task);
    }

    public String workerOf(String task) {
        return pool.workerOf(task);
    }

    public List<String> finished() {
        return pool.finishedIds();
    }

    public int idleWorkers() {
        return pool.idleCount();
    }

    public int queueSize() {
        return pool.queueSize();
    }

    public String submitFailing(String name, int cost, long at) {
        return idOf(pool.submit(name, cost, 0, true, at));
    }

    public List<String> failed() {
        return pool.failedIds();
    }

    public boolean shutdown(long at) {
        return pool.shutdown(at);
    }

    public int shutdownNow(long at) {
        return pool.shutdownNow(at);
    }

    public boolean terminated() {
        return pool.terminated();
    }

    public boolean setPolicy(String policy) {
        return pool.setPolicy(policy);
    }

    public String submitPriority(String name, int cost, int priority, long at) {
        return idOf(pool.submit(name, cost, priority, false, at));
    }

    private static String idOf(Task task) {
        return task == null ? "" : task.id;
    }
}
