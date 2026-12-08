def largest_zero_start(n: int) -> int:
    acc = n
    x = n - 1
    while x >= 1:
        acc &= x
        if acc == 0:
            return x
        x -= 1
