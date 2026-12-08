from collections import Counter


def min_set_size(arr: list[int]) -> int:
    half = len(arr) // 2
    # buckets[c] counts the values that appear exactly c times.
    buckets = [0] * (len(arr) + 1)
    for count in Counter(arr).values():
        buckets[count] += 1
    removed = 0
    chosen = 0
    for count in range(len(arr), 0, -1):
        for _ in range(buckets[count]):
            if removed >= half:
                return chosen
            removed += count
            chosen += 1
    return chosen
