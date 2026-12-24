class MyHashMap:
    def __init__(self):
        self.pairs = []

    def put(self, key: int, value: int) -> None:
        for i, pair in enumerate(self.pairs):
            if pair[0] == key:
                pair[1] = value
                return
        added = [key, value]
        self.pairs.append(added)

    def get(self, key: int) -> int:
        for i, pair in enumerate(self.pairs):
            if pair[0] == key:
                return pair[1]
        return -1

    def remove(self, key: int) -> None:
        for i, pair in enumerate(self.pairs):
            if pair[0] == key:
                del self.pairs[i]
                return
