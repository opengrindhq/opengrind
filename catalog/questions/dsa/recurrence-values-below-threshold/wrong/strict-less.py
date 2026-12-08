def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    # Wrong on purpose: uses a strict less-than, so a value equal to k is dropped.
    s = 0
    out = []
    for x in a:
        s = (x * s + b) % m
        if s < k:
            out.append(s)
    return out
