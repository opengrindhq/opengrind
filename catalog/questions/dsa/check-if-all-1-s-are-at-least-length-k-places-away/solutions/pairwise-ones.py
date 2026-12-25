def k_length_apart(nums: list[int], k: int) -> bool:
    ones = [i for i, v in enumerate(nums) if v == 1]
    for a in range(len(ones)):
        for b in range(a + 1, len(ones)):
            first, second = ones[a], ones[b]
            # The gap: the boxes between these two 1s.
            gap = second - first - 1
            if gap < k:
                return False
    return True
