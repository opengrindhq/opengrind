import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** One member, with who they follow, who they blocked and their own posts. */
class User {
    final String name;
    Audience audience;
    final Set<String> following = new HashSet<>();
    final Set<String> blocked = new HashSet<>();
    final List<Post> posts = new ArrayList<>();

    User(String name, Audience audience) {
        this.name = name;
        this.audience = audience;
    }
}
