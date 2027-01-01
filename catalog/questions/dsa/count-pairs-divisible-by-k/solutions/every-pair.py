def count_pairs(arr: list[int], k: int) -> int:
    total = 0
    n = len(arr)
    for i in range(n - 1):
        for j in range(i + 1, n):
            pair_sum = arr[i] + arr[j]
            over = pair_sum % k  # how far the sum is past a multiple of k
            if over == 0:
                total += 1
    return total
