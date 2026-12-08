def find_kth_number(n: int, k: int) -> int:
    # Step through the dictionary order one number at a time, k - 1 times.
    cur = 1
    for _ in range(k - 1):
        if cur * 10 <= n:
            cur *= 10  # the first child of cur
        else:
            if cur >= n:
                cur //= 10  # climb up until there is a sibling to move to
            cur += 1
            while cur % 10 == 0:
                cur //= 10
    return cur
