class MyHashMap:
    def __init__(self):
        # The index is the key; -1 marks a key with no value.
        missing = -1
        self._values = [missing] * 1000001

    def put(self, key: int, value: int) -> None:
        self._values[key] = value

    def get(self, key: int) -> int:
        value = self._values[key]
        return value

    def remove(self, key: int) -> None:
        missing = -1
        self._values[key] = missing
