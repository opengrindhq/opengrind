def multiply_mod(m: int, n: int) -> int:
    MOD = 1000000007

    # What `count` copies of `copy` add up to.
    def add_up(copy: int, count: int) -> int:
        if count == 0:
            return 0
        spare = copy if count & 1 else 0  # an odd count leaves one copy with no partner
        doubled = (copy << 1) % MOD  # what every pair is worth
        pairs = count >> 1
        rest = add_up(doubled, pairs)
        total = (rest + spare) % MOD
        return total

    return add_up(m % MOD, n)
