def count_exactly_two_zero_bits(low: int, high: int) -> int:
    # Wrong on purpose: the upper end of the range is left out.
    count = 0
    for length in range(3, 31):
        full = (1 << length) - 1
        for i in range(length - 1):
            for j in range(i + 1, length - 1):
                value = full - (1 << i) - (1 << j)
                if low <= value < high:
                    count += 1
    return count
