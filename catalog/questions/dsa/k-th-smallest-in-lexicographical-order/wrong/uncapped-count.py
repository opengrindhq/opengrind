def find_kth_number(n: int, k: int) -> int:
    # Wrong on purpose: each range is counted in full, without capping it at n.
    cur = 1
    k -= 1
    while k > 0:
        steps = 0
        low = high = cur
        while low <= n:
            steps += high - low + 1
            low *= 10
            high = high * 10 + 9
        if steps <= k:
            cur += 1
            k -= steps
        else:
            cur *= 10
            k -= 1
    return cur
