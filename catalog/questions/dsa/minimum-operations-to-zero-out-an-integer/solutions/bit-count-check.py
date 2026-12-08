def min_operations_to_zero(num1: int, num2: int) -> int:
    for count in range(61):
        rest = num1 - count * num2
        if rest >= count and bin(rest).count("1") <= count:
            return count
    return -1
