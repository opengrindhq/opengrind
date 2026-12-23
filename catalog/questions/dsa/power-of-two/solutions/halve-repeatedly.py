def is_power_of_two(n: int) -> bool:
    if n <= 0:
        return False  # zero would stay even forever
    while n % 2 == 0:
        n //= 2
    return n == 1
