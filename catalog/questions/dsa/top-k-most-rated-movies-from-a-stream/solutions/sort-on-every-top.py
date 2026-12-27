class TopMovies:
    def __init__(self, k: int):
        self.k = k
        self.counts = {}  # movie -> its number of ratings

    def rate(self, movie: str) -> None:
        self.counts[movie] = self.counts.get(movie, 0) + 1

    def top(self) -> list[str]:
        # Highest count first, then the smaller name.
        ranked = sorted(self.counts, key=lambda movie: (-self.counts[movie], movie))
        return ranked[:self.k]
