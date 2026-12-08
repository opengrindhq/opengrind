def k_length_apart(nums: list[int], k: int) -> bool:
    # Wrong on purpose: compares the position difference with k, which counts the 1 itself as a gap.
    last = None
    for i, v in enumerate(nums):
        if v == 1:
            if last is not None and i - last < k:
                return False
            last = i
    return True
