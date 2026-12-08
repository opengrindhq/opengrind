def reverse_and_add(n: int) -> int:
    # Wrong on purpose: never checks the value limit, so it keeps going past 4294967295.
    cur = n
    for _ in range(1000):
        s = str(cur)
        if s == s[::-1]:
            return cur
        cur += int(s[::-1])
    s = str(cur)
    return cur if s == s[::-1] else -1
