class Microblog {
    private int clock = 0;
    // user id -> {clock, post id} pairs, oldest first
    private final Map<Integer, List<int[]>> posts = new HashMap<>();
    // user id -> set of followed user ids
    private final Map<Integer, Set<Integer>> follows = new HashMap<>();

    public void publishPost(int userId, int postId) {
        clock++;
        posts.computeIfAbsent(userId, u -> new ArrayList<>()).add(new int[]{clock, postId});
    }

    public List<Integer> getFeed(int userId) {
        Set<Integer> sources = new HashSet<>();
        sources.add(userId);
        sources.addAll(follows.getOrDefault(userId, Collections.emptySet()));
        List<int[]> candidates = new ArrayList<>();
        for (int source : sources) {
            List<int[]> own = posts.getOrDefault(source, Collections.emptyList());
            int start = Math.max(0, own.size() - 10);  // nothing before an account's last ten can be shown
            candidates.addAll(own.subList(start, own.size()));
        }
        candidates.sort((a, b) -> Integer.compare(b[0], a[0]));
        List<Integer> feed = new ArrayList<>();
        for (int i = 0; i < Math.min(10, candidates.size()); i++) {
            feed.add(candidates.get(i)[1]);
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
