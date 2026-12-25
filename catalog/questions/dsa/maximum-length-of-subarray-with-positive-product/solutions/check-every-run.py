def get_max_len(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for start in range(n):
        negatives = 0
        for end in range(start, n):
            # A run through a zero has product 0, and so has every longer one.
            if nums[end] == 0:
                break
            if nums[end] < 0:
                negatives += 1
            length = end - start + 1
            odd = negatives % 2
            # An even count of negatives makes the product positive.
            if odd == 0:
                best = max(best, length)
    return best
