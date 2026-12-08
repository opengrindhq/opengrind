def nth_magical_number(n: int, a: int, b: int) -> int:
    x, found = 0, 0
    while True:
        x += 1
        if x % a == 0 or x % b == 0:
            found += 1
            if found == n:
                return x % (10**9 + 7)
