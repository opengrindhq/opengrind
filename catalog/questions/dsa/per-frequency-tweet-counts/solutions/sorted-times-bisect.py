import bisect


class TweetCounts:
    def __init__(self):
        self.times = {}  # tweet name -> its post times, kept in order

    def record_tweet(self, tweet_name, time):
        bisect.insort(self.times.setdefault(tweet_name, []), time)

    def get_tweet_counts_per_frequency(self, freq, tweet_name, start_time, end_time):
        size = {"minute": 60, "hour": 3600, "day": 86400}[freq]
        times = self.times.get(tweet_name, [])
        counts = []
        for chunk_start in range(start_time, end_time + 1, size):
            chunk_end = min(chunk_start + size - 1, end_time)
            counts.append(bisect.bisect_right(times, chunk_end) - bisect.bisect_left(times, chunk_start))
        return counts
