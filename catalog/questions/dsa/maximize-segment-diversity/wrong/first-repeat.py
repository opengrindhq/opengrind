def max_diversity(values: list[int], k: int) -> int:
    # Wrong on purpose: close each part just before its first repeat, and let the last part take the rest.
    n = len(values)
    total = 0
    start = 0
    for left in range(k, 1, -1):
        seen = {values[start]}
        end = start + 1
        # Leave one value for each later part.
        while end < n - left + 1 and values[end] not in seen:
            seen.add(values[end])
            end += 1
        total += len(seen)
        start = end
    return total + len(set(values[start:]))
