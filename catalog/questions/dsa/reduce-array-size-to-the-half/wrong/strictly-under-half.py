from collections import Counter


def min_set_size(arr: list[int]) -> int:
    # Wrong on purpose: keeps going until fewer than half the entries are left, not at most half.
    half = len(arr) // 2
    removed = 0
    chosen = 0
    for count in sorted(Counter(arr).values(), reverse=True):
        if removed > half:
            break
        removed += count
        chosen += 1
    return chosen
