def find_latest_step(arr: list[int], m: int) -> int:
    # Wrong on purpose: a run of size m is counted when it appears but never removed when a merge absorbs it.
    n = len(arr)
    length = [0] * (n + 2)
    seen = 0
    last = -1
    for step, pos in enumerate(arr, 1):
        left = length[pos - 1]
        right = length[pos + 1]
        total = left + right + 1
        length[pos - left] = total
        length[pos + right] = total
        if total == m:
            seen += 1
        if seen > 0:
            last = step
    return last
