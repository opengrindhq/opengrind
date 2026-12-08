def count_pairs(arr: list[int], k: int) -> int:
    total = 0
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            if (arr[i] + arr[j]) % k == 0:
                total += 1
    return total
