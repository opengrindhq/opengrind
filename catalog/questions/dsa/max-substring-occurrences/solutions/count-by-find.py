def max_occurrences(arr: list[str], target: str) -> str:
    best = arr[0]
    best_count = -1
    for s in arr:
        count = 0
        start = 0
        pos = s.find(target, start)
        while pos != -1:
            count += 1
            start = pos + 1
            pos = s.find(target, start)
        if count > best_count:
            best, best_count = s, count
    return best
