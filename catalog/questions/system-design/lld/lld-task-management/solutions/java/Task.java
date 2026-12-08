import java.util.ArrayList;
import java.util.List;

class Task {
    final String id;
    final String title;
    final String owner;
    final long due;
    String status;
    final List<Change> moves = new ArrayList<>();

    Task(String id, String title, String owner, long due, String status) {
        this.id = id;
        this.title = title;
        this.owner = owner;
        this.due = due;
        this.status = status;
    }
}
