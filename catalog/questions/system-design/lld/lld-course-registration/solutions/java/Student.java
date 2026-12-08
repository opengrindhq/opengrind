import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Student {
    final String name;
    final List<Course> enrolled = new ArrayList<>();
    final Set<String> completed = new HashSet<>();

    Student(String name) {
        this.name = name;
    }

    int creditLoad() {
        int load = 0;
        for (Course course : enrolled) load += course.credits;
        return load;
    }
}
