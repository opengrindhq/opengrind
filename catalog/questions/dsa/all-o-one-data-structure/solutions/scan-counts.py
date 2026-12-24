class AllOne:
    def __init__(self):
        self.counts: dict[str, int] = {}  # key -> its count

    def inc(self, key: str) -> None:
        self.counts[key] = self.counts.get(key, 0) + 1

    def dec(self, key: str) -> None:
        self.counts[key] -= 1
        if self.counts[key] == 0:
            del self.counts[key]

    def get_max_key(self) -> str:
        best, highest = "", 0
        for stored, count in self.counts.items():
            if count > highest:
                best, highest = stored, count
        return best

    def get_min_key(self) -> str:
        best, lowest = "", float("inf")
        for stored, count in self.counts.items():
            if count < lowest:
                best, lowest = stored, count
        return best
