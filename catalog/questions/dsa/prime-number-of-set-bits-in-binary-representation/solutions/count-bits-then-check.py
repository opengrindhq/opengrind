def count_prime_set_bits(left: int, right: int) -> int:
    # Every number here has at most 19 set bits, so these are all the prime counts that can occur.
    prime_counts = {2, 3, 5, 7, 11, 13, 17, 19}
    return sum(bin(x).count("1") in prime_counts for x in range(left, right + 1))
