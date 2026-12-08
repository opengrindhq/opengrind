import heapq


class TopMovies:
    # Wrong on purpose: a movie already in the heap keeps its old count when it is rated again.
    def __init__(self, k: int):
        self.k = k
        self.counts = {}
        self.heap = []
        self.inside = set()

    def rate(self, movie: str) -> None:
        self.counts[movie] = self.counts.get(movie, 0) + 1
        if movie in self.inside:
            return
        count = self.counts[movie]
        if len(self.heap) < self.k:
            heapq.heappush(self.heap, (count, movie))
            self.inside.add(movie)
        elif count > self.heap[0][0]:
            _, out = heapq.heapreplace(self.heap, (count, movie))
            self.inside.discard(out)
            self.inside.add(movie)

    def top(self) -> list[str]:
        return [movie for _, movie in sorted(self.heap, key=lambda entry: (-entry[0], entry[1]))]
