# Wrong on purpose: one target value for the whole array, ignoring the K positions.
def min_replacements(arr: list[int], k: int) -> int:
    counts = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    return len(arr) - max(counts.values())
