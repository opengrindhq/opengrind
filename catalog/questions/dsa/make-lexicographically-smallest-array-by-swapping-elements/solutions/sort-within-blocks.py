def lexicographically_smallest_array(nums: list[int], limit: int) -> list[int]:
    order = sorted(range(len(nums)), key=lambda i: nums[i])
    answer = list(nums)
    start = 0
    for end in range(1, len(order) + 1):
        # A block ends where the next value is more than the limit above the one before it.
        if end == len(order) or nums[order[end]] - nums[order[end - 1]] > limit:
            block = order[start:end]
            positions = sorted(block)
            values = sorted(nums[i] for i in block)
            for pos, value in zip(positions, values):
                answer[pos] = value
            start = end
    return answer
