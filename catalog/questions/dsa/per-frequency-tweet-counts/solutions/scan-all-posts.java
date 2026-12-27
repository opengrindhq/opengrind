class TweetCounts {
    private record Post(String name, int time) {}

    private final List<Post> posts = new ArrayList<>();  // in the order they were recorded

    public TweetCounts() {}

    public void recordTweet(String tweetName, int time) {
        posts.add(new Post(tweetName, time));
    }

    public List<Integer> getTweetCountsPerFrequency(String freq, String tweetName, int startTime, int endTime) {
        long size = freq.equals("minute") ? 60 : freq.equals("hour") ? 3600 : 86400;
        List<Integer> counts = new ArrayList<>();
        for (long chunkStart = startTime; chunkStart <= endTime; chunkStart += size) {
            long chunkEnd = Math.min(chunkStart + size - 1, endTime);
            List<Integer> inside = new ArrayList<>();
            for (Post post : posts) {
                int t = post.time();
                if (post.name().equals(tweetName) && chunkStart <= t && t <= chunkEnd) inside.add(t);
            }
            counts.add(inside.size());
        }
        return counts;
    }
}
