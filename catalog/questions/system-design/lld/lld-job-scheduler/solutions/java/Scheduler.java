import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Keeps every job, starts the due ones on free workers, and decides what happens when a run ends. */
class Scheduler {
    private final Map<String, Job> jobs = new LinkedHashMap<>();
    private final DueQueue queue = new DueQueue();
    private final WorkerPool pool;
    private RetryPolicy retry = new RetryPolicy(0, 0);

    Scheduler(int workers) {
        pool = new WorkerPool(workers);
    }

    boolean add(String name, Schedule schedule) {
        if (name.isEmpty() || jobs.containsKey(name) || !schedule.valid()) return false;
        Job job = new Job(name, jobs.size(), schedule);
        jobs.put(name, job);
        queue.push(job);
        return true;
    }

    List<String> tick(long now) {
        List<String> started = new ArrayList<>();
        while (pool.hasFree()) {
            Job job = queue.popDue(now);
            if (job == null) break;
            job.start(now, pool.take());
            started.add(job.name + "@W-" + job.worker);
        }
        return started;
    }

    boolean finish(String name) {
        Job job = runningJob(name);
        if (job == null) return false;
        pool.release(job.worker);
        job.results.add("ok");
        job.failures = 0;
        settle(job, "done");
        return true;
    }

    boolean fail(String name, long now) {
        Job job = runningJob(name);
        if (job == null) return false;
        pool.release(job.worker);
        job.results.add("failed");
        long again = retry.nextTry(job.failures, now);
        if (again >= 0) {
            job.failures++;
            requeue(job, again);
        } else {
            job.failures = 0;
            settle(job, "failed");
        }
        return true;
    }

    boolean cancel(String name) {
        Job job = jobs.get(name);
        if (job == null || !job.state.equals("waiting")) return false;
        queue.remove(job);
        job.state = "cancelled";
        return true;
    }

    void setRetries(int retries, long delay) {
        if (retries >= 0 && delay >= 0) retry = new RetryPolicy(retries, delay);
    }

    Job jobOf(String name) {
        return jobs.get(name);
    }

    private Job runningJob(String name) {
        Job job = jobs.get(name);
        return job != null && job.state.equals("running") ? job : null;
    }

    /** A run ended for good: wait for the next due time, or stop in endState if there is none. */
    private void settle(Job job, String endState) {
        if (job.nextRegular < 0) {
            job.state = endState;
        } else {
            requeue(job, job.nextRegular);
        }
    }

    private void requeue(Job job, long due) {
        job.state = "waiting";
        job.due = due;
        queue.push(job);
    }
}
