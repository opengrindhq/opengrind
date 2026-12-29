import heapq


class _Worst:
    # Wrong on purpose: places with equal scores are never compared by name.
    __slots__ = ("name", "score")

    def __init__(self, name: str, score: int):
        self.name = name
        self.score = score

    def __lt__(self, other: "_Worst") -> bool:
        return self.score < other.score


class _Best:
    __slots__ = ("item",)

    def __init__(self, item: _Worst):
        self.item = item

    def __lt__(self, other: "_Best") -> bool:
        return other.item < self.item


class SORTracker:
    def __init__(self):
        self.top = []
        self.rest = []

    def add(self, name: str, score: int) -> None:
        heapq.heappush(self.top, _Worst(name, score))
        moved = heapq.heappop(self.top)
        heapq.heappush(self.rest, _Best(moved))

    def get(self) -> str:
        best = heapq.heappop(self.rest).item
        heapq.heappush(self.top, best)
        return self.top[0].name
