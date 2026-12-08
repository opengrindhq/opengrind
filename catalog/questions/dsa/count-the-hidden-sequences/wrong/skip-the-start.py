def number_of_arrays(differences: list[int], lower: int, upper: int) -> int:
    # Wrong on purpose: the starting 0 is left out of the lowest and highest points.
    total = low = high = differences[0]
    for step in differences[1:]:
        total += step
        low = min(low, total)
        high = max(high, total)
    return max(0, (upper - high) - (lower - low) + 1)
