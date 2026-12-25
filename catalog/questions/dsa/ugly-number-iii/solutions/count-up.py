def nth_ugly_number(n: int, a: int, b: int, c: int) -> int:
    x, found = 0, 0
    while True:
        x += 1
        rest_a, rest_b, rest_c = x % a, x % b, x % c
        if rest_a == 0 or rest_b == 0 or rest_c == 0:
            found += 1  # at least one of the three divides x
        if found == n:
            return x
