def min_replacements(arr: list[int], k: int) -> int:
    kept = 0
    for r in range(k):
        counts = {}
        for x in arr[r::k]:
            counts[x] = counts.get(x, 0) + 1
        kept += max(counts.values())
    return len(arr) - kept
