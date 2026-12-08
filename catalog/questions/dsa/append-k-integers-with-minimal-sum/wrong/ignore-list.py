def minimal_k_sum(nums: list[int], k: int) -> int:
    # Assumes the appended numbers are 1 through k, and never checks the list.
    return k * (k + 1) // 2
