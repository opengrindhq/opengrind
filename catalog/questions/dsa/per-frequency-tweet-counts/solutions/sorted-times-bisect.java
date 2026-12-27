class TweetCounts {
    private final Map<String, List<Integer>> times = new HashMap<>();  // each name's post times, kept in order

    public TweetCounts() {}

    public void recordTweet(String tweetName, int time) {
        List<Integer> list = times.computeIfAbsent(tweetName, k -> new ArrayList<>());
        int place = lowerBound(list, time);  // how many times are earlier
        list.add(place, time);
    }

    public List<Integer> getTweetCountsPerFrequency(String freq, String tweetName, int startTime, int endTime) {
        long size = freq.equals("minute") ? 60 : freq.equals("hour") ? 3600 : 86400;
        List<Integer> list = times.getOrDefault(tweetName, Collections.emptyList());
        List<Integer> counts = new ArrayList<>();
        for (long chunkStart = startTime; chunkStart <= endTime; chunkStart += size) {
            long chunkEnd = Math.min(chunkStart + size - 1, endTime);
            int first = lowerBound(list, chunkStart);    // the first time in the chunk or later
            int after = lowerBound(list, chunkEnd + 1);  // the first time after the chunk
            int count = after - first;
            counts.add(count);
        }
        return counts;
    }

    // Index of the first time that is at least target.
    private static int lowerBound(List<Integer> list, long target) {
        int lo = 0, hi = list.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (list.get(mid) < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
