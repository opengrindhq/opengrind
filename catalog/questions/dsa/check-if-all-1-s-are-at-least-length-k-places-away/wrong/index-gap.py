def k_length_apart(nums: list[int], k: int) -> bool:
    # Wrong on purpose: compares how far apart the two positions are with k. That is one more than the gap.
    last = None
    for i, v in enumerate(nums):
        if v == 1:
            if last is not None:
                apart = i - last
                if apart < k:
                    return False
            last = i
    return True
