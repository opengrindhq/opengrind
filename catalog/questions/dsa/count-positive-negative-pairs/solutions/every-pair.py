def count_pairs(arr: list[int]) -> int:
    total = 0
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            if arr[i] == -arr[j]:
                total += 1
    return total
