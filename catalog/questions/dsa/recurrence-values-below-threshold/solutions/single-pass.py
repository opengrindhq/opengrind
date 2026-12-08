def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    out = []
    s = 0
    for x in a:
        s = (x * s + b) % m
        if s <= k:
            out.append(s)
    return out
