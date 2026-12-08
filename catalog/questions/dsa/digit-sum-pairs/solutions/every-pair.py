def count_equal_digit_sum_pairs(nums: list[int]) -> int:
    sums = [sum(int(d) for d in str(x)) for x in nums]
    n = len(nums)
    pairs = 0
    for i in range(n):
        for j in range(i + 1, n):
            if sums[i] == sums[j]:
                pairs += 1
    return pairs if pairs > 0 else -1
