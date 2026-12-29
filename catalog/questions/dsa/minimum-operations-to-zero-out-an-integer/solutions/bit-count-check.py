def min_operations_to_zero(num1: int, num2: int) -> int:
    for count in range(61):
        rest = num1 - count * num2  # what the powers of two must add up to
        binary = format(rest, "b")
        ones = binary.count("1")
        if ones <= count <= rest:
            return count
    return -1
