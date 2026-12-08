def max_occurrences(arr: list[str], target: str) -> str:
    # Wrong on purpose: str.count skips past each match, so overlapping matches are lost.
    best = arr[0]
    best_count = arr[0].count(target)
    for s in arr[1:]:
        count = s.count(target)
        if count > best_count:
            best, best_count = s, count
    return best
