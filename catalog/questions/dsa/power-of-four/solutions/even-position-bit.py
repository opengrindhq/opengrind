def is_power_of_four(n: int) -> bool:
    # 0x55555555 has ones only at the even bit positions, so the last test checks the lone bit's position.
    return n > 0 and (n & (n - 1)) == 0 and (n & 0x55555555) != 0
