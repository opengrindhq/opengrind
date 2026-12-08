from collections import deque


class RecommendationIndex:
    def __init__(self, ratings: list[int]):
        self.ratings = ratings
        self.links = [[] for _ in ratings]

    def _group(self, start: int) -> set[int]:
        seen = {start}
        queue = deque([start])
        while queue:
            x = queue.popleft()
            for y in self.links[x]:
                if y not in seen:
                    seen.add(y)
                    queue.append(y)
        return seen

    def add_similarity(self, a: int, b: int) -> bool:
        joined = b not in self._group(a)
        self.links[a].append(b)
        self.links[b].append(a)
        return joined

    def recommend(self, movie: int, k: int) -> list[int]:
        others = [m for m in self._group(movie) if m != movie]
        others.sort(key=lambda m: (-self.ratings[m], m))
        return others[:k]
