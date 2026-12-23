def num_subarrays_with_sum(nums: list[int], goal: int) -> int:
    seen = {0: 1}  # how many times each running total has come up; the empty start counts once
    prefix = 0
    answer = 0
    for x in nums:
        prefix += x
        need = prefix - goal  # the total just before a stretch that ends here and sums to goal
        found = seen.get(need, 0)
        answer += found
        seen[prefix] = seen.get(prefix, 0) + 1
    return answer
