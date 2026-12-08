import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Holds the members and the posts, and checks every request before it changes anything. */
class Network {
    private final Map<String, User> users = new HashMap<>();
    private final Map<String, Post> posts = new HashMap<>();
    private final Map<String, PostKind> kinds = new LinkedHashMap<>();
    private final Map<String, Audience> audiences = new LinkedHashMap<>();
    private final Access access = new Access();
    private final Feed feedBuilder = new Feed();
    private int count = 0;

    Network() {
        kinds.put("text", new Text());
        kinds.put("photo", new Photo());
        kinds.put("link", new Link());
        audiences.put("public", new Everyone());
        audiences.put("followers", new Followers());
        audiences.put("private", new OnlyMe());
    }

    boolean addUser(String name) {
        if (name.isEmpty() || users.containsKey(name)) {
            return false;
        }
        users.put(name, new User(name, audiences.get("public")));
        return true;
    }

    boolean follow(String follower, String followee) {
        User a = users.get(follower);
        User b = users.get(followee);
        if (a == null || b == null || a == b || a.following.contains(followee)) {
            return false;
        }
        if (a.blocked.contains(followee) || b.blocked.contains(follower)) {
            return false;
        }
        a.following.add(followee);
        return true;
    }

    boolean unfollow(String follower, String followee) {
        User a = users.get(follower);
        if (a == null || !a.following.contains(followee)) {
            return false;
        }
        a.following.remove(followee);
        return true;
    }

    int followerCount(String user) {
        int total = 0;
        for (User u : users.values()) {
            if (u.following.contains(user)) {
                total++;
            }
        }
        return total;
    }

    Post publish(String author, String kindName, String content, long at) {
        User user = users.get(author);
        PostKind kind = kinds.get(kindName);
        if (user == null || kind == null || !kind.valid(content)) {
            return null;
        }
        count++;
        Post post = new Post("P-" + count, count, user, kind, content, user.audience, at);
        posts.put(post.id, post);
        user.posts.add(post);
        return post;
    }

    boolean setVisibility(String user, String level) {
        User member = users.get(user);
        Audience audience = audiences.get(level);
        if (member == null || audience == null) {
            return false;
        }
        member.audience = audience;
        return true;
    }

    boolean canSee(String viewer, String postId) {
        User member = users.get(viewer);
        Post post = posts.get(postId);
        return member != null && post != null && access.canSee(member, post);
    }

    String describe(String viewer, String postId) {
        if (!canSee(viewer, postId)) {
            return null;
        }
        Post post = posts.get(postId);
        return post.kind.describe(post.content);
    }

    List<String> feed(String user, int limit) {
        User member = users.get(user);
        if (member == null) {
            return new ArrayList<>();
        }
        return feedBuilder.build(member, users, access, limit);
    }

    boolean block(String user, String other) {
        User a = users.get(user);
        User b = users.get(other);
        if (a == null || b == null || a == b || a.blocked.contains(other)) {
            return false;
        }
        a.blocked.add(other);
        a.following.remove(other);
        b.following.remove(user);
        return true;
    }
}
