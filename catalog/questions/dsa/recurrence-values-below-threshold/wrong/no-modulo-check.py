def recurrence_values_below_threshold(a: list[int], b: int, k: int, m: int) -> list[int]:
    # Wrong on purpose: checks the unreduced sum against k, but keeps the reduced value for the next step.
    s = 0
    out = []
    for x in a:
        total = x * s + b
        s = total % m
        if total <= k:
            out.append(s)
    return out
