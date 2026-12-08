import java.util.List;

/** The class the tests call. It only passes calls along to the tracker. */
class TaskManager {
    private final Tracker tracker = new Tracker();

    public TaskManager() {
    }

    public String addProject(String name) {
        return tracker.addProject(name);
    }

    public String addTask(String project, String title, String owner, long due) {
        return tracker.addTask(project, title, owner, due);
    }

    public String status(String task) {
        return tracker.status(task);
    }

    public String ownerOf(String task) {
        return tracker.ownerOf(task);
    }

    public List<String> tasksOf(String project) {
        return tracker.tasksOf(project);
    }

    public boolean move(String task, String status, String by) {
        return tracker.move(task, status, by);
    }

    public List<String> log(String task) {
        return tracker.log(task);
    }

    public List<String> overdue(String project, long today) {
        return tracker.overdue(project, today);
    }

    public int countByStatus(String project, String status) {
        return tracker.countByStatus(project, status);
    }

    public List<String> tasksOfOwner(String owner) {
        return tracker.tasksOfOwner(owner);
    }

    public boolean addTransition(String fromStatus, String toStatus) {
        return tracker.addTransition(fromStatus, toStatus);
    }
}
