def check_powers_of_three(n: int) -> bool:
    # Wrong on purpose: only the first step is checked, so 2 left over at a later step goes unseen.
    return n % 3 != 2
