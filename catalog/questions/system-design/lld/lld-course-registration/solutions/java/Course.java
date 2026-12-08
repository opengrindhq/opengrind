import java.util.ArrayList;
import java.util.List;

class Course {
    final String code;
    final int seats;
    int credits = 3;
    Slot slot = null;
    final List<String> prerequisites = new ArrayList<>();
    final List<Student> roster = new ArrayList<>();
    final List<Student> waiting = new ArrayList<>();

    Course(String code, int seats) {
        this.code = code;
        this.seats = seats;
    }

    boolean isFull() {
        return roster.size() >= seats;
    }

    int seatsLeft() {
        return seats - roster.size();
    }
}
