def min_operations_to_zero(num1: int, num2: int) -> int:
    # Wrong on purpose: the remainder only has to be non-negative, not at least the number of moves.
    for count in range(61):
        rest = num1 - count * num2
        if rest >= 0 and bin(rest).count("1") <= count:
            return count
    return -1
