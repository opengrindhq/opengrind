def minimum_pair_removal(nums: list[int]) -> int:
    values = list(nums)
    operations = 0
    while any(values[i] > values[i + 1] for i in range(len(values) - 1)):
        best = 0
        best_sum = values[0] + values[1]
        for i in range(1, len(values) - 1):
            total = values[i] + values[i + 1]
            if total <= best_sum:
                best, best_sum = i, total
        values[best:best + 2] = [best_sum]
        operations += 1
    return operations
