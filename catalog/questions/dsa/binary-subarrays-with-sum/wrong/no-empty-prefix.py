def num_subarrays_with_sum(nums: list[int], goal: int) -> int:
    # Wrong on purpose: the table starts empty, so stretches that begin at the first element are missed.
    seen = {}
    prefix = 0
    answer = 0
    for x in nums:
        prefix += x
        answer += seen.get(prefix - goal, 0)
        seen[prefix] = seen.get(prefix, 0) + 1
    return answer
