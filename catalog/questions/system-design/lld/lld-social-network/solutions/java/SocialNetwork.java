import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class SocialNetwork {
    private final Network network = new Network();

    public SocialNetwork() {
    }

    public boolean addUser(String name) {
        return network.addUser(name);
    }

    public boolean follow(String follower, String followee) {
        return network.follow(follower, followee);
    }

    public boolean unfollow(String follower, String followee) {
        return network.unfollow(follower, followee);
    }

    public int followerCount(String user) {
        return network.followerCount(user);
    }

    public String post(String author, String text, long at) {
        return postId(network.publish(author, "text", text, at));
    }

    public List<String> feed(String user, int limit) {
        return network.feed(user, limit);
    }

    public boolean setVisibility(String user, String level) {
        return network.setVisibility(user, level);
    }

    public boolean canSee(String viewer, String postId) {
        return network.canSee(viewer, postId);
    }

    public String postOf(String author, String kind, String content, long at) {
        return postId(network.publish(author, kind, content, at));
    }

    public String describe(String viewer, String postId) {
        String line = network.describe(viewer, postId);
        return line == null ? "" : line;
    }

    public boolean block(String user, String other) {
        return network.block(user, other);
    }

    private static String postId(Post post) {
        return post == null ? "" : post.id;
    }
}
