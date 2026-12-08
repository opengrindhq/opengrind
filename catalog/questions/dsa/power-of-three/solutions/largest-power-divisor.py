def is_power_of_three(n):
    # 1162261467 is three to the power 19, the largest power of three that fits in 32 bits.
    return n > 0 and 1162261467 % n == 0
