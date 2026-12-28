def reverse_and_add(n: int) -> int:
    limit = 4294967295
    most = 1000  # additions allowed
    cur = n
    step = 0  # additions made so far
    while True:
        s = str(cur)
        back = s[::-1]
        if s == back:
            return cur
        if step == most:
            return -1
        reverse = int(back)  # leading zeros disappear here
        cur += reverse
        step += 1
        if cur > limit:
            return -1
