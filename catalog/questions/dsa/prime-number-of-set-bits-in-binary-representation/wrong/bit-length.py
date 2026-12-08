def count_prime_set_bits(left: int, right: int) -> int:
    # Wrong on purpose: uses the number of binary digits instead of the number of ones.
    prime_counts = {2, 3, 5, 7, 11, 13, 17, 19}
    return sum(x.bit_length() in prime_counts for x in range(left, right + 1))
