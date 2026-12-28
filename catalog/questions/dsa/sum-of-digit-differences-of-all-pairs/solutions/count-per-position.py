def sum_digit_differences(nums: list[int]) -> int:
    n = len(nums)
    width = len(str(nums[0]))
    square = n * n  # every number set against every number, itself included
    total = 0
    power = 1
    for pos in range(width):
        counts = [0] * 10
        for x in nums:
            counts[x // power % 10] += 1
        cells = [c * c for c in counts]  # c numbers that share a digit agree in c * c cells of the square
        same = sum(cells)
        differ = (square - same) // 2  # the square holds each pair twice
        total += differ
        power *= 10
    return total
