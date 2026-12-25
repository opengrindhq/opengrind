def consecutive_numbers_sum(n: int) -> int:
    # Wrong on purpose: only tries runs of up to about the square root of n numbers.
    count = 0
    k = 1
    while k * k <= n:
        rest = n - k * (k - 1) // 2
        first = rest // k
        left_over = rest % k
        if left_over == 0:
            count += 1
        k += 1
    return count
