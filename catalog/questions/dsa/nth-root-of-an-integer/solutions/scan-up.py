def nth_root(n: int, m: int) -> int:
    x = 1
    while True:
        power = x ** n
        if power == m:
            return x
        if power > m:
            return -1
        x += 1
