def count_pairs(arr: list[int]) -> int:
    total = 0
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            matches = arr[i] == -arr[j]
            if matches:
                total += 1
    return total
