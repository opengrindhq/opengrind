def triangular_sum(nums: list) -> int:
    values = list(nums)
    length = len(values)
    while length > 1:
        for i in range(length - 1):
            values[i] = (values[i] + values[i + 1]) % 10
        length -= 1
    return values[0]
