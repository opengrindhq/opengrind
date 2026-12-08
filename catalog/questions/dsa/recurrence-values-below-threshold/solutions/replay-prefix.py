def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    out = []
    for i in range(len(a)):
        s = 0
        for x in a[:i + 1]:
            s = (x * s + b) % m
        if s <= k:
            out.append(s)
    return out
