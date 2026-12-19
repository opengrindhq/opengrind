def insert(intervals: list[list[int]], new_interval: list[int]) -> list[list[int]]:
    # Add the new interval, sort everything by start, then merge neighbours that share a point.
    ordered = sorted(intervals + [new_interval])
    merged = []
    for start, end in ordered:
        if merged and start <= merged[-1][1]:
            merged[-1][1] = max(merged[-1][1], end)
        else:
            merged.append([start, end])
    return merged
