def smallest_number(n: int, t: int) -> int:
    # Wrong on purpose: starts one past n, so n itself is never considered.
    x = n + 1
    while True:
        product = 1
        for digit in str(x):
            product *= int(digit)
        if product % t == 0:
            return x
        x += 1
