def apply_range_updates(length: int, updates: list[list[int]]) -> list[int]:
    diff = [0] * (length + 1)
    for start, end, inc in updates:
        diff[start] += inc
        diff[end + 1] -= inc
    out = []
    running = 0
    for i in range(length):
        running += diff[i]
        out.append(running)
    return out
