def maximum_k_to_sort(nums: list[int]) -> int:
    # Every out-of-place number must be swapped, so k must be a subset of its bits.
    mask = -1
    moved = False
    for i, value in enumerate(nums):
        if value != i:
            mask &= value
            moved = True
    return mask if moved else 0
