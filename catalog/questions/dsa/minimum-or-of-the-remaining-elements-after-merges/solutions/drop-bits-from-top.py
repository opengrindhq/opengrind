def min_or_after_operations(nums: list[int], k: int) -> int:
    def fits(allowed):
        # Fewest merges that leave every value using only allowed bits; a piece closes as soon as its AND fits.
        segments = 0
        cur = -1  # all bits set
        for x in nums:
            cur &= x
            if (cur & ~allowed) == 0:
                segments += 1
                cur = -1
        if segments == 0:
            return False
        # Each piece of length L costs L - 1 merges; the unfinished tail joins the last closed piece.
        return len(nums) - segments <= k

    ans = (1 << 30) - 1
    for bit in range(29, -1, -1):
        candidate = ans & ~(1 << bit)
        if fits(candidate):
            ans = candidate
    return ans
