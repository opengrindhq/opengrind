class MyHashMap:
    # Wrong on purpose: a stored 0 is read back as a missing key.
    def __init__(self):
        self.values = [-1] * 1000001

    def put(self, key: int, value: int) -> None:
        self.values[key] = value

    def get(self, key: int) -> int:
        return self.values[key] if self.values[key] > 0 else -1

    def remove(self, key: int) -> None:
        self.values[key] = -1
