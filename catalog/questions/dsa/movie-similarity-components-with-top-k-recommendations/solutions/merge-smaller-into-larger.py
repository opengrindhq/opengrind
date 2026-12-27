import heapq


class RecommendationIndex:
    def __init__(self, ratings: list[int]):
        self.parent = list(range(len(ratings)))
        # Each group keeps a heap of (-rating, movie). The smallest entry is in front: the best movie.
        self.heaps = [[(-rating, movie)] for movie, rating in enumerate(ratings)]

    def _find(self, x: int) -> int:
        while self.parent[x] != x:
            self.parent[x] = self.parent[self.parent[x]]
            x = self.parent[x]
        return x

    def add_similarity(self, a: int, b: int) -> bool:
        large, small = self._find(a), self._find(b)
        if large == small:
            return False
        if len(self.heaps[large]) < len(self.heaps[small]):
            large, small = small, large
        for key, moved in self.heaps[small]:
            heapq.heappush(self.heaps[large], (key, moved))
        self.heaps[small] = []
        self.parent[small] = large
        return True

    def recommend(self, movie: int, k: int) -> list[int]:
        heap = self.heaps[self._find(movie)]
        taken = []
        result = []
        while heap and len(result) < k:
            front = heapq.heappop(heap)
            taken.append(front)
            other = front[1]
            if other != movie:
                result.append(other)
        # Put every entry back, so later queries see the whole group.
        for item in taken:
            heapq.heappush(heap, item)
        return result
