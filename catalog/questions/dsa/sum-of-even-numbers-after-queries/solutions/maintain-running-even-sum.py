def sum_even_after_queries(nums: list[int], queries: list[list[int]]) -> list[int]:
    even_sum = sum(x for x in nums if x % 2 == 0)
    result = []
    for val, idx in queries:
        old_val = nums[idx]
        if old_val % 2 == 0:
            even_sum -= old_val
        new_val = old_val + val
        nums[idx] = new_val
        if new_val % 2 == 0:
            even_sum += new_val
        result.append(even_sum)
    return result
