def min_moves(a: list[int]) -> int:
    unreachable = float("inf")

    def options(x):
        return [(-x, 1), (0, 0), (x, 1)]

    # Each pair is a value the latest index can end on, with the fewest moves that get there.
    prev = options(a[0])
    for i in range(1, len(a)):
        cur = []
        for value, cost in options(a[i]):
            cheapest = unreachable
            for end, spent in prev:
                if end < value and spent < cheapest:
                    cheapest = spent
            moves = cheapest + cost
            if moves < unreachable:
                cur.append((value, moves))
        if not cur:
            return -1
        prev = cur
    return min(moves for _, moves in prev)
