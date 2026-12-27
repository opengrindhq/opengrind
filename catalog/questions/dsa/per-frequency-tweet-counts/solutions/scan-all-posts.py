class TweetCounts:
    def __init__(self):
        self.posts = []  # (tweet name, time) in the order they were recorded

    def record_tweet(self, tweet_name, time):
        self.posts.append((tweet_name, time))

    def get_tweet_counts_per_frequency(self, freq, tweet_name, start_time, end_time):
        size = {"minute": 60, "hour": 3600, "day": 86400}[freq]
        counts = []
        for chunk_start in range(start_time, end_time + 1, size):
            chunk_end = min(chunk_start + size - 1, end_time)
            inside = [t for name, t in self.posts if name == tweet_name and chunk_start <= t <= chunk_end]
            counts.append(len(inside))
        return counts
