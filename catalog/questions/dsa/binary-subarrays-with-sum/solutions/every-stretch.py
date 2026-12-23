def num_subarrays_with_sum(nums: list[int], goal: int) -> int:
    answer = 0
    for start in range(len(nums)):
        total = 0
        for end in range(start, len(nums)):
            total += nums[end]  # the sum of the stretch from start to end
            if total == goal:
                answer += 1
    return answer
