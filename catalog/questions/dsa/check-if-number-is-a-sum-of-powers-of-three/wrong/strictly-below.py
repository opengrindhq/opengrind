def check_powers_of_three(n: int) -> bool:
    # Wrong on purpose: greedy that takes the largest power strictly below what is left, so n = 3, 9, 27... fail.
    used = set()
    while n > 0:
        p = 1
        while p * 3 < n:
            p *= 3
        if p in used:
            return False
        used.add(p)
        n -= p
    return True
