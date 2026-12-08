def sum_even_after_queries(nums: list[int], queries: list[list[int]]) -> list[int]:
    even_sum = sum(x for x in nums if x % 2 == 0)
    result = []
    for val, idx in queries:
        old_val = nums[idx]
        nums[idx] = old_val + val
        # Mistake: assuming only even additions change even sum
        if val % 2 == 0 and old_val % 2 == 0:
            even_sum += val
        result.append(even_sum)
    return result
