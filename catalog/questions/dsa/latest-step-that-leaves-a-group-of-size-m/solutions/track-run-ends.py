def find_latest_step(arr: list[int], m: int) -> int:
    n = len(arr)
    # length[i] is only read at the two ends of a run, where it holds that run's size.
    length = [0] * (n + 2)
    exact = 0  # how many runs have exactly m filled cells right now
    last = -1
    for step, pos in enumerate(arr, 1):
        left = length[pos - 1]
        right = length[pos + 1]
        if left == m:
            exact -= 1
        if right == m:
            exact -= 1
        total = left + right + 1
        length[pos - left] = total
        length[pos + right] = total
        if total == m:
            exact += 1
        if exact > 0:
            last = step
    return last
