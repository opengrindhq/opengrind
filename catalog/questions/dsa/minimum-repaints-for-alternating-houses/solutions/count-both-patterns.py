def min_repaints(color: list[int]) -> int:
    mismatches = 0
    for i, c in enumerate(color):
        if c != i % 2:
            mismatches += 1
    return min(mismatches, len(color) - mismatches)
