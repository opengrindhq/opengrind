def lexicographically_smallest_array(nums: list[int], limit: int) -> list[int]:
    # Wrong on purpose: a block ends when a value is more than the limit above the block's first value.
    order = sorted(range(len(nums)), key=lambda i: nums[i])
    answer = list(nums)
    start = 0
    first = nums[order[0]]
    for end in range(1, len(order) + 1):
        if end == len(order) or nums[order[end]] - first > limit:
            block = order[start:end]
            positions = sorted(block)
            values = sorted(nums[i] for i in block)
            for pos, value in zip(positions, values):
                answer[pos] = value
            start = end
            if end < len(order):
                first = nums[order[end]]
    return answer
