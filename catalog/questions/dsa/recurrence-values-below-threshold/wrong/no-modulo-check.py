def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    # Wrong on purpose: compares the total with k, before the remainder is taken.
    running = 0
    out = []
    for x in a:
        total = x * running + b
        running = total % m
        if total <= k:
            out.append(running)
    return out
