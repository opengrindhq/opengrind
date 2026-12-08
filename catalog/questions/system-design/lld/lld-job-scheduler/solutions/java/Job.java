import java.util.ArrayList;
import java.util.List;

/** One job: its schedule, where it is in its life, and how its runs ended. */
class Job {
    final String name;
    /** The order it was scheduled in, which breaks ties. */
    final int seq;
    final Schedule schedule;
    String state = "waiting";
    long due;
    long nextRegular = -1;
    int worker = 0;
    int runs = 0;
    int failures = 0;
    final List<String> results = new ArrayList<>();

    Job(String name, int seq, Schedule schedule) {
        this.name = name;
        this.seq = seq;
        this.schedule = schedule;
        this.due = schedule.first();
    }

    void start(long now, int worker) {
        state = "running";
        this.worker = worker;
        runs++;
        nextRegular = schedule.nextAfter(now);
    }
}
