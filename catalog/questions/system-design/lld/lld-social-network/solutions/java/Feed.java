import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/** Builds a feed when it is asked for: gathers, filters through the gate, sorts and cuts. */
class Feed {
    List<String> build(User viewer, Map<String, User> users, Access access, int limit) {
        List<String> ids = new ArrayList<>();
        if (limit <= 0) {
            return ids;
        }
        List<Post> seen = new ArrayList<>();
        gather(viewer, viewer, access, seen);
        for (String name : viewer.following) {
            gather(viewer, users.get(name), access, seen);
        }
        seen.sort((a, b) -> a.at != b.at ? Long.compare(b.at, a.at) : Integer.compare(b.number, a.number));
        for (int i = 0; i < seen.size() && i < limit; i++) {
            ids.add(seen.get(i).id);
        }
        return ids;
    }

    private void gather(User viewer, User author, Access access, List<Post> into) {
        for (Post post : author.posts) {
            if (access.canSee(viewer, post)) {
                into.add(post);
            }
        }
    }
}
