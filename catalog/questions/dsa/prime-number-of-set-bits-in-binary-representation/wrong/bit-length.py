def count_prime_set_bits(left: int, right: int) -> int:
    # Wrong on purpose: uses the number of binary digits instead of the number of ones.
    prime_counts = {2, 3, 5, 7, 11, 13, 17, 19}
    count = 0
    for x in range(left, right + 1):
        digits = x.bit_length()
        if digits in prime_counts:
            count += 1
    return count
