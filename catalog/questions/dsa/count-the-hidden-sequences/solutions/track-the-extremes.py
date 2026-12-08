def number_of_arrays(differences: list[int], lower: int, upper: int) -> int:
    total = low = high = 0
    for step in differences:
        total += step
        low = min(low, total)
        high = max(high, total)
    # The first value can rise until the highest point reaches upper, and fall until the lowest point reaches lower.
    return max(0, (upper - high) - (lower - low) + 1)
