from collections import Counter


class MajorityChecker:
    def __init__(self, arr: list[int]):
        self.arr = arr

    def query(self, left: int, right: int, threshold: int) -> int:
        # Count every value in the window and return the one that reaches the threshold.
        counts = Counter(self.arr[left:right + 1])
        for value, c in counts.items():
            if c >= threshold:
                return value
        return -1
