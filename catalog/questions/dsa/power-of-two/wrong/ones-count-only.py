def is_power_of_two(n: int) -> bool:
    # Wrong on purpose: counts the one bits and ignores the sign.
    return bin(n).count("1") == 1
