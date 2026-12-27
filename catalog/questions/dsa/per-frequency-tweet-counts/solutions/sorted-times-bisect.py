import bisect


class TweetCounts:
    def __init__(self):
        self.times = {}  # tweet name -> its post times, kept in order

    def record_tweet(self, tweet_name, time):
        times = self.times.setdefault(tweet_name, [])
        place = bisect.bisect_left(times, time)  # how many times are earlier
        times.insert(place, time)

    def get_tweet_counts_per_frequency(self, freq, tweet_name, start_time, end_time):
        size = {"minute": 60, "hour": 3600, "day": 86400}[freq]
        times = self.times.get(tweet_name, [])
        counts = []
        for chunk_start in range(start_time, end_time + 1, size):
            chunk_end = min(chunk_start + size - 1, end_time)
            first = bisect.bisect_left(times, chunk_start)  # the first time in the chunk or later
            after = bisect.bisect_right(times, chunk_end)  # the first time after the chunk
            count = after - first
            counts.append(count)
        return counts
