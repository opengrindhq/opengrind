def sum_of_multiples(n: int) -> int:
    # Wrong on purpose: adds the three sums and never takes away the numbers they share.
    def part(k: int) -> int:
        m = n // k
        return k * m * (m + 1) // 2

    singles = part(3) + part(5) + part(7)
    return singles
