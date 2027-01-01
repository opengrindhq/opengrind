def count_ideal_numbers_in_range(low: int, high: int) -> int:
    # Wrong on purpose: counts every multiple of 3 or 5, whatever else divides it, and misses 1.
    def multiples(top: int) -> int:
        return top // 3 + top // 5 - top // 15

    return multiples(high) - multiples(low - 1)
