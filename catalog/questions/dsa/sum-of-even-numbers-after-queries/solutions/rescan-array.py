def sum_even_after_queries(nums: list[int], queries: list[list[int]]) -> list[int]:
    result = []
    for val, idx in queries:
        nums[idx] += val
        total = 0
        for x in nums:
            if x % 2 == 0:
                total += x
        result.append(total)
    return result
