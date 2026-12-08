def nums_same_consec_diff(n: int, k: int) -> list[int]:
    level = list(range(1, 10))
    for _ in range(n - 1):
        grown = []
        for value in level:
            last = value % 10
            # A set keeps k = 0 from adding the same digit twice.
            for digit in {last + k, last - k}:
                if 0 <= digit <= 9:
                    grown.append(value * 10 + digit)
        level = grown
    return level
