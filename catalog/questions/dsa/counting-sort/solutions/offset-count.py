def counting_sort(arr: list[int]) -> list[int]:
    lo, hi = min(arr), max(arr)
    counts = [0] * (hi - lo + 1)  # one counter for every value from lo to hi
    for x in arr:
        slot = x - lo  # the smallest value lands in slot 0
        counts[slot] += 1
    out = []
    for i, copies in enumerate(counts):
        value = i + lo  # the shift undone
        out.extend([value] * copies)
    return out
