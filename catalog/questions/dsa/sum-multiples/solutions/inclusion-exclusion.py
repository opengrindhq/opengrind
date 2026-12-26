def sum_of_multiples(n: int) -> int:
    def part(k: int) -> int:
        # The multiples of k up to n are k, 2k, ... mk, where m is n // k. Their sum is k * (1 + ... + m).
        m = n // k
        return k * m * (m + 1) // 2

    singles = part(3) + part(5) + part(7)
    pairs = part(15) + part(21) + part(35)  # numbers that two of the divisors share
    triple = part(105)  # numbers that all three share
    return singles - pairs + triple
