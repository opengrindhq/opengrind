def count_equal_subarrays(arr: list[int]) -> int:
    n = len(arr)
    count = 0
    for start in range(n):
        for end in range(start, n):
            ones = sum(arr[start:end + 1])
            length = end - start + 1
            if ones * 2 == length:
                count += 1
    return count
