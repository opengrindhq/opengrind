def count_houses(n: int) -> int:
    def build(left: int, below: int) -> int:
        # The next row must be narrower than the one below, and must not cost more than the cards left.
        widest = min(below - 1, (left + 1) // 3)
        if left == 0:
            return 1
        houses = 0
        for t in range(widest, 0, -1):
            cost = 3 * t - 1
            houses += build(left - cost, t)
        return houses

    total = build(n, n + 1)  # nothing is under the bottom row, so its width is limited only by n
    return total
