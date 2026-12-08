import heapq


class _Worst:
    # Orders places so that the one ranked lower is the smaller one.
    __slots__ = ("name", "score")

    def __init__(self, name: str, score: int):
        self.name = name
        self.score = score

    def __lt__(self, other: "_Worst") -> bool:
        if self.score != other.score:
            return self.score < other.score
        return self.name > other.name


class _Best:
    # Flips the order, so the best place is the smallest one.
    __slots__ = ("item",)

    def __init__(self, item: _Worst):
        self.item = item

    def __lt__(self, other: "_Best") -> bool:
        return other.item < self.item


class SORTracker:
    def __init__(self):
        # top holds the best places returned so far, with the worst of them on top.
        # rest holds every other place, with the best of them on top.
        self.top = []
        self.rest = []

    def add(self, name: str, score: int) -> None:
        heapq.heappush(self.top, _Worst(name, score))
        heapq.heappush(self.rest, _Best(heapq.heappop(self.top)))

    def get(self) -> str:
        item = heapq.heappop(self.rest).item
        heapq.heappush(self.top, item)
        return self.top[0].name
