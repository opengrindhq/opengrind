def smallest_number(n: int, t: int) -> int:
    x = n
    while True:
        product = 1
        for digit in str(x):
            product *= int(digit)
        if product % t == 0:
            return x
        x += 1
