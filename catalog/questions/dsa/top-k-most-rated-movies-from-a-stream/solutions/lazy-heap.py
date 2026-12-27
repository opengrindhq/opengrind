import heapq


class TopMovies:
    def __init__(self, k: int):
        self.k = k
        self.counts = {}  # movie -> its number of ratings now, always up to date
        self.heap = []    # one entry for every rating, best entry in front; some are out of date

    def rate(self, movie: str) -> None:
        count = self.counts.get(movie, 0) + 1
        self.counts[movie] = count
        # heapq puts the smallest entry in front, so the count is negated to order by.
        heapq.heappush(self.heap, (-count, movie, count))

    def top(self) -> list[str]:
        kept = []
        while self.heap and len(kept) < self.k:
            _, movie, stored = self.heap[0]
            now = self.counts[movie]
            entry = heapq.heappop(self.heap)
            # An entry is up to date only if it holds the movie's count now.
            if stored == now:
                kept.append(entry)
        # The kept entries are still good, so they go back for the next call.
        for entry in kept:
            heapq.heappush(self.heap, entry)
        return [movie for _, movie, _ in kept]
