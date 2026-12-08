def sum_of_multiples(n: int) -> int:
    # Wrong on purpose: adds each family of multiples without taking out the overlaps.
    def part(k: int) -> int:
        m = n // k
        return k * m * (m + 1) // 2
    return part(3) + part(5) + part(7)
