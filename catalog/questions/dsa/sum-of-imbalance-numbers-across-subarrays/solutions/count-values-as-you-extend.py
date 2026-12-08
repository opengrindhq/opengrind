def sum_imbalance_numbers(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for start in range(n):
        present = [False] * (n + 2)
        distinct = 0
        adjacent = 0
        for end in range(start, n):
            value = nums[end]
            if not present[value]:
                present[value] = True
                distinct += 1
                if present[value - 1]:
                    adjacent += 1
                if present[value + 1]:
                    adjacent += 1
            total += distinct - 1 - adjacent
    return total
