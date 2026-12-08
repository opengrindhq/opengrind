class AllOne:
    def __init__(self):
        self.counts: dict[str, int] = {}

    def inc(self, key: str) -> None:
        self.counts[key] = self.counts.get(key, 0) + 1

    def dec(self, key: str) -> None:
        self.counts[key] -= 1
        if self.counts[key] == 0:
            del self.counts[key]

    def get_max_key(self) -> str:
        return max(self.counts, key=self.counts.get, default="")

    def get_min_key(self) -> str:
        return min(self.counts, key=self.counts.get, default="")
