def min_replacements(arr: list[int], k: int) -> int:
    kept = 0
    for r in range(k):
        group = arr[r::k]
        counts = {}
        common = group[0]
        for x in group:
            counts[x] = counts.get(x, 0) + 1
            if counts[x] > counts[common]:
                common = x
        best = counts[common]
        kept += best
    return len(arr) - kept
