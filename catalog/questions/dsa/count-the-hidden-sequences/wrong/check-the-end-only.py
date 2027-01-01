def number_of_arrays(differences: list[int], lower: int, upper: int) -> int:
    # Wrong on purpose: only the first and last hidden values are kept inside the range.
    total = sum(differences)
    low = min(0, total)
    high = max(0, total)
    return max(0, (upper - high) - (lower - low) + 1)
