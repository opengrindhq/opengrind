def min_cost(n: int, cuts: list[int]) -> int:
    # Wrong on purpose: the cuts are made in the order they were listed.
    pieces = [(0, n)]
    total = 0
    for c in cuts:
        for index, (a, b) in enumerate(pieces):
            if a < c < b:
                total += b - a
                pieces[index:index + 1] = [(a, c), (c, b)]
                break
    return total
