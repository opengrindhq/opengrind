def lexicographically_smallest_array(nums: list[int], limit: int) -> list[int]:
    # Wrong on purpose: a block ends when a value is more than the limit above the block's first value.
    n = len(nums)
    order = sorted(range(n), key=lambda i: nums[i])
    ranked = [nums[i] for i in order]
    answer = list(nums)
    start = 0
    for end in range(1, n + 1):
        first = ranked[start]
        last = ranked[end - 1]
        climb = ranked[end] - first if end < n else limit + 1
        if climb > limit:
            positions = sorted(order[start:end])
            values = ranked[start:end]
            for pos, value in zip(positions, values):
                answer[pos] = value
            start = end
    return answer
