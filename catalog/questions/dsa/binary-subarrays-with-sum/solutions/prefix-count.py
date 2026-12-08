def num_subarrays_with_sum(nums: list[int], goal: int) -> int:
    seen = {0: 1}  # the empty start has a running total of zero
    prefix = 0
    answer = 0
    for x in nums:
        prefix += x
        answer += seen.get(prefix - goal, 0)
        seen[prefix] = seen.get(prefix, 0) + 1
    return answer
