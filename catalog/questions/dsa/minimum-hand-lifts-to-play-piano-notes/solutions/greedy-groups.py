def min_lifts(notes: list[int], k: int) -> int:
    groups = 1
    low = high = notes[0]
    for x in notes[1:]:
        low = min(low, x)
        high = max(high, x)
        if high - low > k:
            groups += 1
            low = high = x
    return groups - 1
