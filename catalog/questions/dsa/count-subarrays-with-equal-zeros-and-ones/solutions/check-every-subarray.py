def count_equal_subarrays(arr: list[int]) -> int:
    n = len(arr)
    total = 0
    for start in range(n):
        for end in range(start, n):
            ones = sum(arr[start:end + 1])
            length = end - start + 1
            if ones * 2 == length:
                total += 1
    return total
