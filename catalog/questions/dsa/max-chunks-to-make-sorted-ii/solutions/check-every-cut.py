def max_chunks_to_sorted(arr: list[int]) -> int:
    n = len(arr)
    no_value_after = float("inf")
    chunks = 0
    for i in range(n):
        left_largest = max(arr[j] for j in range(i + 1))
        right_smallest = min((arr[j] for j in range(i + 1, n)), default=no_value_after)
        if left_largest <= right_smallest:
            chunks += 1
    return chunks
