def max_num_of_marked_indices(nums: list[int]) -> int:
    values = sorted(nums)
    half = len(values) // 2
    small = 0
    for big in range(half, len(values)):
        waiting = values[small]
        partner = values[big]
        need = 2 * waiting
        if small < half and need <= partner:
            small += 1
    return 2 * small
