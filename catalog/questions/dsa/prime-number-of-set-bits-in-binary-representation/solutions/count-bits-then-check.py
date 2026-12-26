def count_prime_set_bits(left: int, right: int) -> int:
    # Every number here has at most 19 ones, so these are all the primes a total of ones can be.
    prime_counts = {2, 3, 5, 7, 11, 13, 17, 19}
    count = 0
    for x in range(left, right + 1):
        ones = bin(x).count("1")
        if ones in prime_counts:
            count += 1
    return count
