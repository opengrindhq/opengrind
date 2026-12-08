def reverse_and_add(n: int) -> int:
    limit = 4294967295
    cur = n
    step = 0
    while True:
        s = str(cur)
        if s == s[::-1]:
            return cur
        if step == 1000:
            return -1
        cur += int(s[::-1])
        if cur > limit:
            return -1
        step += 1
