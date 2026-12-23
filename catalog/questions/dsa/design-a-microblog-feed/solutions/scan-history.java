class Microblog {
    // {post id, author} in publishing order
    private final List<int[]> history = new ArrayList<>();
    // user id -> set of followed user ids
    private final Map<Integer, Set<Integer>> follows = new HashMap<>();

    public void publishPost(int userId, int postId) {
        history.add(new int[]{postId, userId});
    }

    public List<Integer> getFeed(int userId) {
        Set<Integer> wanted = new HashSet<>(follows.getOrDefault(userId, Collections.emptySet()));
        wanted.add(userId);
        List<Integer> feed = new ArrayList<>();
        for (int i = history.size() - 1; i >= 0; i--) {  // from the newest post back
            int postId = history.get(i)[0], author = history.get(i)[1];
            if (wanted.contains(author)) {
                feed.add(postId);
                if (feed.size() == 10) break;
            }
        }
        return feed;
    }

    public void follow(int followerId, int followeeId) {
        follows.computeIfAbsent(followerId, u -> new HashSet<>()).add(followeeId);
    }

    public void unfollow(int followerId, int followeeId) {
        Set<Integer> set = follows.get(followerId);
        if (set != null) {
            set.remove(followeeId);
        }
    }
}
