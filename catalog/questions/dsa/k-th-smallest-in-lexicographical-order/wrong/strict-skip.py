def find_kth_number(n: int, k: int) -> int:
    # Wrong on purpose: skips a block only when it is strictly smaller than the moves left, so a block that
    # ends exactly at the answer is entered instead.
    cur = 1
    k -= 1
    while k > 0:
        steps = 0
        low = high = cur
        while low <= n:
            steps += min(high, n) - low + 1
            low *= 10
            high = high * 10 + 9
        if steps < k:
            cur += 1
            k -= steps
        else:
            cur *= 10
            k -= 1
    return cur
