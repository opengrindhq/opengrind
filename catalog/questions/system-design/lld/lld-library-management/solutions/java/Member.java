import java.util.ArrayList;
import java.util.List;

/** A person who borrows, with the copies they hold and the fines they owe. */
class Member {
    final String id;
    final String name;
    final List<Copy> loans = new ArrayList<>();
    int owed = 0;

    Member(String id, String name) {
        this.id = id;
        this.name = name;
    }
}
