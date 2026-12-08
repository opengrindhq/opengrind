def check_powers_of_three(n: int) -> bool:
    # Each power may be used once, so every digit of n in base three must be 0 or 1.
    while n > 0:
        if n % 3 == 2:
            return False
        n //= 3
    return True
