def count_prime_set_bits(left: int, right: int) -> int:
    # Wrong on purpose: treats 1 as a prime number.
    prime_counts = {1, 2, 3, 5, 7, 11, 13, 17, 19}
    return sum(bin(x).count("1") in prime_counts for x in range(left, right + 1))
