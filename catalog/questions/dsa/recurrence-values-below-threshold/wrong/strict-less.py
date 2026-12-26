def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    # Wrong on purpose: uses a strict less-than, so a running value equal to k is left out.
    running = 0
    out = []
    for x in a:
        total = x * running + b
        running = total % m
        if running < k:
            out.append(running)
    return out
