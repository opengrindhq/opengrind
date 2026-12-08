def get_max_len(nums: list[int]) -> int:
    # Wrong on purpose: when a piece has an odd number of negatives, it drops only the first value.
    best, start, n = 0, 0, len(nums)
    for i in range(n + 1):
        if i == n or nums[i] == 0:
            piece = nums[start:i]
            length = len(piece)
            if sum(1 for x in piece if x < 0) % 2 == 1:
                length -= 1
            best = max(best, length)
            start = i + 1
    return best
