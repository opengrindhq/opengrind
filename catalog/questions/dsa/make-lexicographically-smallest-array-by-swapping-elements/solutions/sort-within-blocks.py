def lexicographically_smallest_array(nums: list[int], limit: int) -> list[int]:
    n = len(nums)
    order = sorted(range(n), key=lambda i: nums[i])  # positions, from smallest value to largest
    ranked = [nums[i] for i in order]
    answer = list(nums)
    start = 0
    for end in range(1, n + 1):
        last = ranked[end - 1]  # the largest value in the block so far
        gap = ranked[end] - last if end < n else limit + 1  # nothing left: the block must end
        if gap > limit:
            positions = sorted(order[start:end])
            values = ranked[start:end]
            for pos, value in zip(positions, values):
                answer[pos] = value
            start = end
    return answer
