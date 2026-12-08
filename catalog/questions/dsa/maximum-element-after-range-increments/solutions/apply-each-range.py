def max_after_range_increments(n: int, operations: list[list[int]]) -> int:
    arr = [0] * (n + 1)
    for l, r in operations:
        for i in range(l, r + 1):
            arr[i] += 1
    return max(arr[1:])
