def check_powers_of_three(n: int) -> bool:
    # Wrong on purpose: only the last digit is checked, so a 2 further up goes unseen.
    return n % 3 != 2
