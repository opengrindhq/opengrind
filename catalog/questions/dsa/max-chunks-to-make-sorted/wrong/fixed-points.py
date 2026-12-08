def max_chunks_to_sorted(arr: list[int]) -> int:
    # Wrong on purpose: counts only the positions where the value already sits in its own place.
    return sum(1 for i, value in enumerate(arr) if value == i)
