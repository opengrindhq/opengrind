def k_length_apart(nums: list[int], k: int) -> bool:
    last = None
    for i, v in enumerate(nums):
        if v == 1:
            # Zeros between this 1 and the previous one: their positions minus one.
            if last is not None and i - last - 1 < k:
                return False
            last = i
    return True
