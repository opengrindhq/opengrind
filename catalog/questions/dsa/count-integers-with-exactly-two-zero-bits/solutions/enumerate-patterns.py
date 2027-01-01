def count_exactly_two_zero_bits(low: int, high: int) -> int:
    count = 0
    longest = high.bit_length()
    for length in range(3, longest + 1):
        full = (1 << length) - 1
        for i in range(length - 1):
            for j in range(i + 1, length - 1):
                first = 1 << i
                second = 1 << j
                value = full - first - second
                if low <= value <= high:
                    count += 1
    return count
