def count_subsets(values: list[int], low: int, high: int) -> int:
    n = len(values)
    count = 0
    for mask in range(1 << n):
        total = 0
        for i in range(n):
            if mask >> i & 1:
                total += values[i]
        if low <= total <= high:
            count += 1
    return count
