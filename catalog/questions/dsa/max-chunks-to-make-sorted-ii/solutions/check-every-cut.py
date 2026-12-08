def max_chunks_to_sorted(arr: list[int]) -> int:
    n = len(arr)
    chunks = 0
    for i in range(n):
        left_largest = max(arr[: i + 1])
        right_smallest = min(arr[i + 1 :]) if i + 1 < n else 10**18
        if left_largest <= right_smallest:
            chunks += 1
    return chunks
