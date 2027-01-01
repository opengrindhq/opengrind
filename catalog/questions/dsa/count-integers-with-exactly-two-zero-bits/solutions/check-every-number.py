def count_exactly_two_zero_bits(low: int, high: int) -> int:
    count = 0
    for x in range(low, high + 1):
        binary = bin(x)[2:]
        zeros = binary.count("0")
        if zeros == 2:
            count += 1
    return count
