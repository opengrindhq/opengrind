def nums_same_consec_diff(n: int, k: int) -> list[int]:
    # Wrong on purpose: only ever goes up by k, never down.
    level = list(range(1, 10))
    for _ in range(n - 1):
        grown = []
        for value in level:
            digit = value % 10 + k
            if digit <= 9:
                grown.append(value * 10 + digit)
        level = grown
    return level
