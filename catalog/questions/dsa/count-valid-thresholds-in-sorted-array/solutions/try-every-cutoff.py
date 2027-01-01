def count_valid_thresholds(complexities: list[int], a: int, b: int) -> int:
    highest = max(complexities)
    count = 0
    # Below 1 nothing is below the cutoff, and past the highest value nothing is at or above it.
    for cutoff in range(1, highest + 1):
        below = 0
        for value in complexities:
            if value < cutoff:
                below += 1
        rest = len(complexities) - below
        if below == b and rest == a:
            count += 1
    return count
