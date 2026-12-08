def apply_range_updates(length: int, updates: list[list[int]]) -> list[int]:
    # Wrong on purpose: the value is taken off at the last cell instead of just past it.
    diff = [0] * length
    for start, end, inc in updates:
        diff[start] += inc
        diff[end] -= inc
    out = []
    running = 0
    for d in diff:
        running += d
        out.append(running)
    return out
