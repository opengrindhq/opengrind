def cool_sequence(n: int) -> list[int]:
    # Wrong on purpose: fixes the sum by swapping the last pick for the next multiple, without checking it.
    if n <= 2:
        return [-1]
    if n == 3:
        return [2, 3, 25]
    pool = [x for x in range(4, 60001) if x % 2 == 0 or x % 3 == 0]
    chosen = pool[:n - 2]
    if (5 + sum(chosen)) % 6:
        chosen[-1] = pool[n - 2]
    return [2, 3] + chosen
