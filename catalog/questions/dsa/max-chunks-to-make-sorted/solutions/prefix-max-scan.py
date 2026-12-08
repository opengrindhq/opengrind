def max_chunks_to_sorted(arr: list[int]) -> int:
    chunks = 0
    highest = -1
    for i, value in enumerate(arr):
        highest = max(highest, value)
        # The first i + 1 values are exactly 0 to i when their largest value is i.
        if highest == i:
            chunks += 1
    return chunks
