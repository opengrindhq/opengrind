import bisect


class TweetCounts:
    # Wrong on purpose: every chunk is counted over its full length, even past end_time.
    def __init__(self):
        self.times = {}

    def record_tweet(self, tweet_name, time):
        bisect.insort(self.times.setdefault(tweet_name, []), time)

    def get_tweet_counts_per_frequency(self, freq, tweet_name, start_time, end_time):
        size = {"minute": 60, "hour": 3600, "day": 86400}[freq]
        times = self.times.get(tweet_name, [])
        counts = []
        for chunk_start in range(start_time, end_time + 1, size):
            chunk_end = chunk_start + size - 1
            counts.append(bisect.bisect_right(times, chunk_end) - bisect.bisect_left(times, chunk_start))
        return counts
