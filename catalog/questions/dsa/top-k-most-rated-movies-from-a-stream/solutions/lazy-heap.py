import heapq


class TopMovies:
    def __init__(self, k: int):
        self.k = k
        self.counts = {}
        self.heap = []

    def rate(self, movie: str) -> None:
        count = self.counts.get(movie, 0) + 1
        self.counts[movie] = count
        heapq.heappush(self.heap, (-count, movie))

    def top(self) -> list[str]:
        kept = []
        while self.heap and len(kept) < self.k:
            neg, movie = heapq.heappop(self.heap)
            # An entry is current only if it still holds the movie's latest count.
            if self.counts[movie] == -neg:
                kept.append((neg, movie))
        for entry in kept:
            heapq.heappush(self.heap, entry)
        return [movie for _, movie in kept]
