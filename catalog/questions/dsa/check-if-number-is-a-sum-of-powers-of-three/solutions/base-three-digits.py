def check_powers_of_three(n: int) -> bool:
    while n > 0:
        # Only the power 1 is not a multiple of 3, and it can be used only once.
        leftover = n % 3
        if leftover == 2:
            return False
        # Now 3, 9, 27 act as 1, 3, 9, so it is the same question on a smaller number.
        n //= 3
    return True
