import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the projects and tasks, gives out ids, and asks the workflow whether a move is allowed. */
class Tracker {
    private final Map<String, Project> projects = new LinkedHashMap<>();
    private final Map<String, Task> tasks = new LinkedHashMap<>();
    private final Workflow workflow = new Workflow();

    String addProject(String name) {
        if (name.isEmpty()) return "";
        String id = "P-" + (projects.size() + 1);
        projects.put(id, new Project(id, name));
        return id;
    }

    String addTask(String project, String title, String owner, long due) {
        Project found = projects.get(project);
        if (found == null || title.isEmpty() || owner.isEmpty() || due < 0) return "";
        String id = "T-" + (tasks.size() + 1);
        Task task = new Task(id, title, owner, due, Workflow.START);
        tasks.put(id, task);
        found.tasks.add(task);
        return id;
    }

    String status(String task) {
        Task found = tasks.get(task);
        return found == null ? "" : found.status;
    }

    String ownerOf(String task) {
        Task found = tasks.get(task);
        return found == null ? "" : found.owner;
    }

    List<String> tasksOf(String project) {
        List<String> ids = new ArrayList<>();
        Project found = projects.get(project);
        if (found != null) {
            for (Task task : found.tasks) ids.add(task.id);
        }
        return ids;
    }

    boolean move(String task, String status, String by) {
        Task found = tasks.get(task);
        if (found == null || by.isEmpty() || !workflow.canMove(found.status, status)) return false;
        found.moves.add(new Change(found.status, status, by));
        found.status = status;
        return true;
    }

    List<String> log(String task) {
        List<String> lines = new ArrayList<>();
        Task found = tasks.get(task);
        if (found != null) {
            for (Change change : found.moves) lines.add(change.line());
        }
        return lines;
    }

    List<String> overdue(String project, long today) {
        List<String> ids = new ArrayList<>();
        Project found = projects.get(project);
        if (found == null) return ids;
        List<Task> late = new ArrayList<>();
        for (Task task : found.tasks) {
            if (!task.status.equals("done") && task.due < today) late.add(task);
        }
        late.sort((a, b) -> Long.compare(a.due, b.due));
        for (Task task : late) ids.add(task.id);
        return ids;
    }

    int countByStatus(String project, String status) {
        Project found = projects.get(project);
        int count = 0;
        if (found != null) {
            for (Task task : found.tasks) {
                if (task.status.equals(status)) count++;
            }
        }
        return count;
    }

    List<String> tasksOfOwner(String owner) {
        List<String> ids = new ArrayList<>();
        for (Task task : tasks.values()) {
            if (task.owner.equals(owner)) ids.add(task.id);
        }
        return ids;
    }

    boolean addTransition(String fromStatus, String toStatus) {
        return workflow.allow(fromStatus, toStatus);
    }
}
