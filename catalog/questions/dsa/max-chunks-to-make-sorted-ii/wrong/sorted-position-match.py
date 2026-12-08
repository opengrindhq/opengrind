def max_chunks_to_sorted(arr: list[int]) -> int:
    ordered = sorted(arr)
    chunks = 0
    largest = -1
    for i, value in enumerate(arr):
        largest = max(largest, value)
        if largest == ordered[i]:
            chunks += 1
    return chunks
