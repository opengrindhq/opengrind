class MajorityChecker:
    def __init__(self, arr: list[int]):
        self.arr = arr

    def query(self, left: int, right: int, threshold: int) -> int:
        # Count every value in the window, then return the one that reaches the threshold.
        counts = {}
        for i in range(left, right + 1):
            x = self.arr[i]
            counts[x] = counts.get(x, 0) + 1
        for value, copies in counts.items():
            if copies >= threshold:
                return value
        return -1
