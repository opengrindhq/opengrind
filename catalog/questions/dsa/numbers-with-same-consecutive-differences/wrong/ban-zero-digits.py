def nums_same_consec_diff(n: int, k: int) -> list[int]:
    # Wrong on purpose: treats every 0 digit as off limits, not only a leading one.
    level = list(range(1, 10))
    for _ in range(n - 1):
        grown = []
        for value in level:
            last = value % 10
            for digit in {last + k, last - k}:
                if 1 <= digit <= 9:
                    grown.append(value * 10 + digit)
        level = grown
    return level
