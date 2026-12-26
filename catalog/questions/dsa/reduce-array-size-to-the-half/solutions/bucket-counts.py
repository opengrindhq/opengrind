from collections import Counter


def min_set_size(arr: list[int]) -> int:
    half = len(arr) // 2
    freq = Counter(arr)
    # buckets[c] is how many values appear exactly c times.
    buckets = [0] * (len(arr) + 1)
    for value, count in freq.items():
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
