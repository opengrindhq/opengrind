def has_pair_with_sum(arr: list[int], k: int) -> bool:
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            total = arr[i] + arr[j]
            if total == k:
                return True
    return False
