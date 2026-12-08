def nth_ugly_number(n: int) -> int:
    count = 0
    x = 0
    while count < n:
        x += 1
        rest = x
        for factor in (2, 3, 5):
            while rest % factor == 0:
                rest //= factor
        if rest == 1:
            count += 1
    return x
