def lexicographically_smallest_array(nums: list[int], limit: int) -> list[int]:
    # Wrong on purpose: only values at neighbouring positions are allowed to trade places.
    answer = list(nums)
    start = 0
    for end in range(1, len(nums) + 1):
        if end == len(nums) or abs(nums[end] - nums[end - 1]) > limit:
            answer[start:end] = sorted(nums[start:end])
            start = end
    return answer
