from collections import Counter


def min_set_size(arr: list[int]) -> int:
    half = len(arr) // 2
    removed = 0
    chosen = 0
    for count in sorted(Counter(arr).values(), reverse=True):
        if removed >= half:
            break
        removed += count
        chosen += 1
    return chosen
