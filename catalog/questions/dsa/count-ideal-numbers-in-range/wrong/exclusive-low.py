def count_ideal_numbers_in_range(low: int, high: int) -> int:
    # Wrong on purpose: treats low as exclusive, so a value equal to low is missed.
    count = 0
    p3 = 1
    while p3 <= high:
        v = p3
        while v <= high:
            if v > low:
                count += 1
            v *= 5
        p3 *= 3
    return count
