class RecommendationIndex:
    def __init__(self, ratings: list[int]):
        self.ratings = ratings
        self.links = [[] for _ in ratings]

    def _group(self, start: int) -> set[int]:
        seen = {start}
        frontier = {start}
        while frontier:
            # One link further out, leaving out the movies already seen.
            frontier = {y for x in frontier for y in self.links[x]} - seen
            seen |= frontier
        return seen

    def add_similarity(self, a: int, b: int) -> bool:
        group = self._group(a)
        self.links[a].append(b)
        self.links[b].append(a)
        return b not in group

    def recommend(self, movie: int, k: int) -> list[int]:
        group = self._group(movie)
        others = [m for m in group if m != movie]
        others.sort(key=lambda m: (-self.ratings[m], m))
        return others[:k]
