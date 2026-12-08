def kth_factor(n: int, k: int) -> int:
    count = 0
    for d in range(1, n + 1):
        if n % d == 0:
            count += 1
            if count == k:
                return d
    return -1
