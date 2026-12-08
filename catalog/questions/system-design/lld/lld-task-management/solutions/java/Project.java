import java.util.ArrayList;
import java.util.List;

class Project {
    final String id;
    final String name;
    final List<Task> tasks = new ArrayList<>();

    Project(String id, String name) {
        this.id = id;
        this.name = name;
    }
}
