def reverse_and_add(n: int) -> int:
    # Wrong on purpose: never checks the value limit, so it keeps going past 4294967295.
    cur = n
    for _ in range(1000):
        s = str(cur)
        back = s[::-1]
        if s == back:
            return cur
        reverse = int(back)
        cur += reverse
    s = str(cur)
    return cur if s == s[::-1] else -1
