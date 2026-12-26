def nth_magical_number(n: int, a: int, b: int) -> int:
    x, found = 0, 0
    while True:
        x += 1
        rest_a, rest_b = x % a, x % b
        if rest_a == 0 or rest_b == 0:
            found += 1  # once, even when both divide x
            if found == n:
                return x % (10**9 + 7)
