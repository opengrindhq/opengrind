def k_length_apart(nums: list[int], k: int) -> bool:
    last = None
    for i, v in enumerate(nums):
        if v == 1:
            if last is not None:
                # The gap: the boxes between this 1 and the last one, all zeros.
                gap = i - last - 1
                if gap < k:
                    return False
            last = i
    return True
