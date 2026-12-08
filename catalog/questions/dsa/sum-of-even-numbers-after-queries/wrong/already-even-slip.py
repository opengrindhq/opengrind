def sum_even_after_queries(nums: list[int], queries: list[list[int]]) -> list[int]:
    even_sum = sum(x for x in nums if x % 2 == 0)
    result = []
    for val, idx in queries:
        old_val = nums[idx]
        new_val = old_val + val
        nums[idx] = new_val
        # Mistake: adding new_val without removing old_val
        if new_val % 2 == 0:
            if old_val % 2 != 0:
                even_sum += new_val
            else:
                even_sum += new_val  # should be += val or -= old_val first
        elif old_val % 2 == 0:
            even_sum -= old_val
        result.append(even_sum)
    return result
