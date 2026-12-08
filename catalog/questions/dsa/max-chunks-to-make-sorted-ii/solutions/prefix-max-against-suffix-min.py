def max_chunks_to_sorted(arr: list[int]) -> int:
    n = len(arr)
    no_value_after = 10**18
    smallest_from = [no_value_after] * (n + 1)
    for i in range(n - 1, -1, -1):
        smallest_from[i] = min(arr[i], smallest_from[i + 1])
    chunks = 0
    largest = -1
    for i in range(n):
        largest = max(largest, arr[i])
        if largest <= smallest_from[i + 1]:
            chunks += 1
    return chunks
