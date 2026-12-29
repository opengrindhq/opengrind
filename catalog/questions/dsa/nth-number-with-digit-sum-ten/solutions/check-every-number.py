def nth_number(n: int) -> str:
    cur = 0
    for found in range(1, n + 1):
        # Go up one at a time to the next number whose digits add up to 10.
        cur += 1
        while sum(map(int, str(cur))) != 10:
            cur += 1
    return str(cur)
