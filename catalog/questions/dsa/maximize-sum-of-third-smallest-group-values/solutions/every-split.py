def max_third_sum(nums: list[int]) -> int:
    n = len(nums)
    if n < 3:
        return -1

    def best(end):
        # Highest total for the first `end` values.
        whole = sorted(nums[:end])[2]  # keep them all in one piece
        total = whole
        for cut in range(3, end - 2):
            score = sorted(nums[cut:end])[2]  # the last piece, after the cut
            before = best(cut)
            offer = before + score
            total = max(total, offer)
        return total

    result = best(n)
    return result
