def range_bitwise_and(left: int, right: int) -> int:
    result = left
    for value in range(left + 1, right + 1):
        result &= value
    return result
