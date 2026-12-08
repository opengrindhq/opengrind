import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class JobScheduler {
    private final Scheduler scheduler;

    public JobScheduler(int workers) {
        scheduler = new Scheduler(workers);
    }

    public boolean scheduleOnce(String name, long at) {
        return scheduler.add(name, new Once(at));
    }

    public boolean scheduleEvery(String name, long start, long interval) {
        return scheduler.add(name, new Every(start, interval));
    }

    public List<String> tick(long now) {
        return scheduler.tick(now);
    }

    public boolean finish(String name) {
        return scheduler.finish(name);
    }

    public boolean fail(String name, long now) {
        return scheduler.fail(name, now);
    }

    public boolean cancel(String name) {
        return scheduler.cancel(name);
    }

    public void setRetries(int retries, long delay) {
        scheduler.setRetries(retries, delay);
    }

    public String status(String name) {
        Job job = scheduler.jobOf(name);
        return job == null ? "" : job.state;
    }

    public int runs(String name) {
        Job job = scheduler.jobOf(name);
        return job == null ? 0 : job.runs;
    }

    public List<String> results(String name) {
        Job job = scheduler.jobOf(name);
        return job == null ? new ArrayList<>() : new ArrayList<>(job.results);
    }
}
