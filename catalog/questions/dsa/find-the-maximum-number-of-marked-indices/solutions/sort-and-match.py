def max_num_of_marked_indices(nums: list[int]) -> int:
    values = sorted(nums)
    half = len(values) // 2
    small = 0
    for big in range(half, len(values)):
        need = 2 * values[small]
        if small < half and need <= values[big]:
            small += 1
    return 2 * small
