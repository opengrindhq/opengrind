def max_chunks_to_sorted(arr: list[int]) -> int:
    n = len(arr)
    no_value_after = float("inf")
    smallest_from = [no_value_after] * (n + 1)
    for j in range(n - 1, -1, -1):
        smallest_further = smallest_from[j + 1]
        smallest_from[j] = min(arr[j], smallest_further)
    chunks = 0
    largest = -1
    for i in range(n):
        largest = max(largest, arr[i])
        smallest_after = smallest_from[i + 1]
        if largest <= smallest_after:
            chunks += 1
    return chunks
