def make_integer_beautiful(n: int, target: int) -> int:
    x = 0
    while True:
        m = n + x
        digits = str(m)
        digit_sum = sum(map(int, digits))
        if digit_sum <= target:
            return x
        x += 1
