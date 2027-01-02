def min_moves(a: list[int]) -> int:
    unreachable = float("inf")
    fewest = unreachable
    B = [0] * len(a)

    def rises():
        for i in range(1, len(B)):
            if B[i - 1] >= B[i]:
                return False
        return True

    def build(i, moves):
        nonlocal fewest
        if i == len(a):
            rising = rises()
            if rising:
                fewest = min(fewest, moves)
            return
        for value, cost in [(-a[i], 1), (0, 0), (a[i], 1)]:
            B[i] = value
            build(i + 1, moves + cost)

    build(0, 0)
    return -1 if fewest == unreachable else fewest
